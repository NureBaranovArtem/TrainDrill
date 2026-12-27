#include "net/NetworkTime.h"

#include <esp_sntp.h>
#include <sys/time.h>

namespace {
// The clock starts at 1970, so anything after 2025 means it has been set.
constexpr time_t EARLIEST_VALID_TIME = 1735689600;

// The simulated clock runs about 0.4 % slow, which would distort the reaction times.
constexpr uint32_t SYNC_INTERVAL_MS = 60000;
}

void startTimeSync() {
    sntp_set_sync_interval(SYNC_INTERVAL_MS);
    configTime(0, 0, "time.google.com", "time.cloudflare.com");
}

String toUtc(uint32_t moment) {
    timeval now;
    gettimeofday(&now, nullptr);
    if (now.tv_sec < EARLIEST_VALID_TIME) {
        return String();
    }

    const int64_t nowMs = now.tv_sec * 1000LL + now.tv_usec / 1000;
    const int64_t momentMs = nowMs - (millis() - moment);
    const time_t seconds = momentMs / 1000;
    tm utc;
    gmtime_r(&seconds, &utc);

    char date[20];
    strftime(date, sizeof(date), "%Y-%m-%dT%H:%M:%S", &utc);
    char text[32];
    snprintf(text, sizeof(text), "%s.%03dZ", date, static_cast<int>(momentMs % 1000));
    return text;
}
