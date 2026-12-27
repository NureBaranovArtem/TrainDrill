#pragma once

#include <DHT.h>

#include <optional>

class TemperatureSensor {
public:
    explicit TemperatureSensor(uint8_t pin);

    void begin();

    /// Degrees Celsius, or nothing if the sensor doesn't answer.
    std::optional<float> read();

private:
    DHT dht_;
};
