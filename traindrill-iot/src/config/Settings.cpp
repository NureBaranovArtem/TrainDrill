#include "config/Settings.h"

#include <Preferences.h>

namespace {
constexpr char STORAGE_NAME[] = "traindrill";
constexpr uint32_t POWER_SAVE_FACTOR = 3;
}

uint32_t Settings::pollIntervalMs() const {
    return pollSeconds * 1000UL * (powerSave ? POWER_SAVE_FACTOR : 1);
}

Settings loadSettings() {
    Settings settings;
    Preferences flash;
    flash.begin(STORAGE_NAME);
    if (flash.isKey("wifiSsid")) {
        settings.wifiSsid = flash.getString("wifiSsid");
        settings.wifiPassword = flash.getString("wifiPassword");
        settings.serverUrl = flash.getString("serverUrl");
        settings.deviceKey = flash.getString("deviceKey");
        settings.pollSeconds = flash.getUShort("pollSeconds");
        settings.powerSave = flash.getBool("powerSave");
    }

    flash.end();
    return settings;
}

void saveSettings(const Settings& settings) {
    Preferences flash;
    flash.begin(STORAGE_NAME);
    flash.putString("wifiPassword", settings.wifiPassword);
    flash.putString("serverUrl", settings.serverUrl);
    flash.putString("deviceKey", settings.deviceKey);
    flash.putUShort("pollSeconds", settings.pollSeconds);
    flash.putBool("powerSave", settings.powerSave);
    // Written last: loadSettings takes its presence to mean that every value is stored.
    flash.putString("wifiSsid", settings.wifiSsid);
    flash.end();
}
