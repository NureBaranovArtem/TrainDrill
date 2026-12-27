#pragma once

#include <Arduino.h>

void startTimeSync();

/// Converts a past millis() value to UTC in ISO 8601. Empty until the clock is synchronised.
String toUtc(uint32_t moment);
