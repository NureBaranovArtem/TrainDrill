#pragma once

#include <ArduinoJson.h>
#include <HTTPClient.h>

#include <optional>

#include "core/NotifierState.h"
#include "net/TlsConnection.h"

enum class ApiResult {
    Accepted,
    /// The alert is closed or unknown to the server, so repeating the request is pointless.
    Rejected,
    /// No connection or a server error. Try again in the next cycle.
    Failed
};

/// Requests block until they finish or time out.
class ApiClient {
public:
    void begin();
    void configure(const String& serverUrl, const String& deviceKey);
    bool isConfigured() const;

    std::optional<DeviceCommand> getCommand();
    ApiResult reportDelivered(const std::string& alertId, const String& deviceTime);
    ApiResult confirm(const std::string& alertId, const String& deviceTime, std::optional<float> temperature);
    ApiResult sendHeartbeat(float temperature);

private:
    ApiResult post(const String& path, const JsonDocument& body);
    int send(const char* method, const String& path, const String& body, String& response);
    String describeError(int status);

    // One connection is kept open, because a new TLS handshake for every poll takes too long.
    TlsConnection connection_;
    HTTPClient http_;
    String serverUrl_;
    String deviceKey_;
};
