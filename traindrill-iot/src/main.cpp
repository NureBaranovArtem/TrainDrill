#include <Arduino.h>

#include "config/SerialConsole.h"
#include "config/Settings.h"
#include "core/NotifierState.h"
#include "hw/Button.h"
#include "hw/StatusLed.h"
#include "hw/TemperatureSensor.h"
#include "net/ApiClient.h"
#include "net/NetworkTime.h"
#include "net/WifiConnection.h"

namespace {
constexpr uint8_t BUTTON_PIN = 25;
constexpr uint8_t LED_PIN = 26;
constexpr uint8_t TEMPERATURE_PIN = 27;
constexpr uint32_t HEARTBEAT_INTERVAL_MS = 30000;
constexpr uint32_t LOOP_DELAY_MS = 10;

Settings settings;
SerialConsole console(settings);
NotifierState state;
StatusLed led(LED_PIN);
Button button(BUTTON_PIN);
TemperatureSensor temperatureSensor(TEMPERATURE_PIN);
WifiConnection wifi;
ApiClient api;

uint32_t nextExchangeAt = 0;
uint32_t nextHeartbeatAt = 0;

bool isDue(uint32_t moment) {
    return static_cast<int32_t>(millis() - moment) >= 0;
}

void refreshLed() {
    led.show(state.ledPattern(millis()));
}

void reboot(const char* reason) {
    Serial.printf("Rebooting: %s\r\n", reason);
    Serial.flush();
    ESP.restart();
}

void handleConsole() {
    const ConsoleEvent event = console.poll();
    if (event == ConsoleEvent::None) {
        return;
    }

    if (event == ConsoleEvent::RebootRequested) {
        reboot("console command");
    }

    api.configure(settings.serverUrl, settings.deviceKey);
    nextExchangeAt = millis();
    nextHeartbeatAt = nextExchangeAt;
    if (!api.isConfigured()) {
        state.dropAlert();
    }

    if (event == ConsoleEvent::WifiChanged) {
        wifi.connect(settings.wifiSsid, settings.wifiPassword);
    }
}

void handleButton() {
    uint32_t pressedAt;
    if (!button.takePress(pressedAt)) {
        return;
    }

    if (!state.press(pressedAt)) {
        Serial.println("[button] Pressed, nothing to confirm");
        return;
    }

    Serial.printf("[button] Pressed %lu ms after the alert\r\n", static_cast<unsigned long>(pressedAt - state.shownAt()));
    nextExchangeAt = millis();
}

/// Sends what is still unreported about the alert. Returns false if the server can't be reached.
bool sendReports() {
    while (true) {
        const Report report = state.nextReport();
        if (report == Report::None) {
            return true;
        }

        const bool isConfirmation = report == Report::Confirmed;
        const ApiResult result = isConfirmation
            ? api.confirm(state.alertId(), toUtc(state.pressedAt()), temperatureSensor.read())
            : api.reportDelivered(state.alertId(), toUtc(state.shownAt()));
        if (result == ApiResult::Failed) {
            return false;
        }

        if (result == ApiResult::Accepted) {
            state.reportAccepted(millis());
            Serial.println(isConfirmation ? "[alert] Confirmed" : "[alert] Delivery reported");
        } else {
            state.dropAlert();
            Serial.println("[alert] Closed by the server");
        }

        refreshLed();
    }
}

void applyCommand(const DeviceCommand& command) {
    // A press made before a new alert must not block the press that confirms it.
    handleButton();

    const bool hadAlert = state.hasAlert();
    const bool isNewAlert = state.apply(command, millis());
    refreshLed();

    if (isNewAlert) {
        Serial.printf("[alert] Started: %s\r\n", command.id.c_str());
    } else if (hadAlert && !state.hasAlert()) {
        Serial.println("[alert] Ended by the server");
    }

    if (command.kind == CommandKind::Reboot) {
        reboot("server command");
    }
}

bool sendHeartbeat() {
    const auto temperature = temperatureSensor.read();
    if (!temperature) {
        Serial.println("[sensor] Can't read the temperature, heartbeat postponed");
        return true;
    }

    if (api.sendHeartbeat(*temperature) != ApiResult::Accepted) {
        return false;
    }

    nextHeartbeatAt = millis() + HEARTBEAT_INTERVAL_MS;
    Serial.printf("[heartbeat] Sent, %.1f C\r\n", *temperature);
    return true;
}

/// One round of requests. Returns false if the server can't be reached.
bool exchangeWithServer() {
    if (!sendReports()) {
        return false;
    }

    const auto command = api.getCommand();
    if (!command) {
        return false;
    }

    applyCommand(*command);
    if (!sendReports()) {
        return false;
    }

    return !isDue(nextHeartbeatAt) || sendHeartbeat();
}
}

void setup() {
    Serial.begin(115200);
    Serial.println("\r\nTrainDrill notifier. Type 'help' for the commands.");

    led.begin();
    button.begin();
    temperatureSensor.begin();
    api.begin();

    settings = loadSettings();
    api.configure(settings.serverUrl, settings.deviceKey);
    if (!api.isConfigured()) {
        Serial.println("Set the server address and the device key to start working.");
    }

    wifi.connect(settings.wifiSsid, settings.wifiPassword);
    startTimeSync();
}

void loop() {
    handleConsole();
    wifi.maintain();
    handleButton();

    if (!wifi.isConnected() || !api.isConfigured()) {
        state.setOnline(false);
    } else if (isDue(nextExchangeAt)) {
        nextExchangeAt = millis() + settings.pollIntervalMs();
        state.setOnline(exchangeWithServer());
    }

    refreshLed();
    delay(LOOP_DELAY_MS);
}
