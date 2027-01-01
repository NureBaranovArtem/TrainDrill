#include "net/ApiClient.h"

#include <WiFi.h>

namespace {
constexpr char FIRMWARE_VERSION[] = "1.0.0";
constexpr int32_t CONNECT_TIMEOUT_MS = 10000;
constexpr uint16_t RESPONSE_TIMEOUT_MS = 10000;

bool parseDrillType(const char* text, DrillType& type) {
    if (strcmp(text, "Evacuation") == 0) {
        type = DrillType::Evacuation;
    } else if (strcmp(text, "Shelter") == 0) {
        type = DrillType::Shelter;
    } else if (strcmp(text, "CommunicationCheck") == 0) {
        type = DrillType::CommunicationCheck;
    } else {
        return false;
    }

    return true;
}

std::optional<DeviceCommand> parseCommand(const String& json) {
    JsonDocument document;
    if (deserializeJson(document, json)) {
        return std::nullopt;
    }

    const char* kind = document["kind"] | "";
    DeviceCommand command;
    if (strcmp(kind, "Idle") == 0) {
        return command;
    }

    if (strcmp(kind, "Reboot") == 0) {
        command.kind = CommandKind::Reboot;
        return command;
    }

    command.kind = CommandKind::Alert;
    command.id = document["id"] | "";
    const bool isValidAlert = strcmp(kind, "Alert") == 0
        && !command.id.empty()
        && parseDrillType(document["drillType"] | "", command.drillType);
    if (!isValidAlert) {
        return std::nullopt;
    }

    return command;
}

String commandPath(const std::string& alertId, const char* action) {
    return String("/api/device/commands/") + alertId.c_str() + "/" + action;
}

JsonDocument createReport(const String& deviceTime) {
    JsonDocument body;
    body.to<JsonObject>();
    if (!deviceTime.isEmpty()) {
        body["deviceTime"] = deviceTime;
    }

    return body;
}
}

void ApiClient::begin() {
    connection_.begin();
    http_.setReuse(true);
    http_.setConnectTimeout(CONNECT_TIMEOUT_MS);
    http_.setTimeout(RESPONSE_TIMEOUT_MS);
}

void ApiClient::configure(const String& serverUrl, const String& deviceKey) {
    if (serverUrl != serverUrl_) {
        connection_.stop();
    }

    serverUrl_ = serverUrl;
    deviceKey_ = deviceKey;
}

bool ApiClient::isConfigured() const {
    return !serverUrl_.isEmpty() && !deviceKey_.isEmpty();
}

std::optional<DeviceCommand> ApiClient::getCommand() {
    String response;
    if (send("GET", "/api/device/command", "", response) != HTTP_CODE_OK) {
        return std::nullopt;
    }

    const auto command = parseCommand(response);
    if (!command) {
        Serial.println("[api] Unexpected command from the server");
    }

    return command;
}

ApiResult ApiClient::reportDelivered(const std::string& alertId, const String& deviceTime) {
    return post(commandPath(alertId, "delivered"), createReport(deviceTime));
}

ApiResult ApiClient::confirm(
    const std::string& alertId,
    const String& deviceTime,
    std::optional<float> temperature) {
    JsonDocument body = createReport(deviceTime);
    if (temperature) {
        body["temperature"] = *temperature;
    }

    return post(commandPath(alertId, "confirm"), body);
}

ApiResult ApiClient::sendHeartbeat(float temperature) {
    JsonDocument body;
    body["temperature"] = temperature;
    body["rssi"] = WiFi.RSSI();
    body["uptimeSec"] = millis() / 1000;
    body["firmware"] = FIRMWARE_VERSION;
    return post("/api/device/heartbeat", body);
}

ApiResult ApiClient::post(const String& path, const JsonDocument& body) {
    String json;
    serializeJson(body, json);
    String response;
    const int status = send("POST", path, json, response);
    if (status >= 200 && status < 300) {
        return ApiResult::Accepted;
    }

    const bool isRejected = status == HTTP_CODE_NOT_FOUND || status == HTTP_CODE_CONFLICT;
    return isRejected ? ApiResult::Rejected : ApiResult::Failed;
}

int ApiClient::send(const char* method, const String& path, const String& body, String& response) {
    if (!http_.begin(connection_, serverUrl_ + path)) {
        Serial.println("[api] Invalid server address");
        return HTTPC_ERROR_CONNECTION_REFUSED;
    }

    http_.addHeader("X-Device-Key", deviceKey_);
    if (!body.isEmpty()) {
        http_.addHeader("Content-Type", "application/json");
    }

    const int status = http_.sendRequest(method, body);
    // Without a body, getString() would block until the server closes the connection.
    if (status > 0 && status != HTTP_CODE_NO_CONTENT) {
        response = http_.getString();
    }

    http_.end();

    if (status < 200 || status >= 300) {
        const String reason = status < 0 ? describeError(status) : String(status);
        Serial.printf("[api] %s %s failed: %s\r\n", method, path.c_str(), reason.c_str());
    }

    return status;
}

String ApiClient::describeError(int status) {
    char tlsError[100];
    if (status != HTTPC_ERROR_CONNECTION_REFUSED || connection_.lastError(tlsError, sizeof(tlsError)) >= 0) {
        return HTTPClient::errorToString(status);
    }

    return String("can't connect, last TLS error: ") + tlsError;
}
