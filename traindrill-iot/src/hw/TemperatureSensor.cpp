#include "hw/TemperatureSensor.h"

TemperatureSensor::TemperatureSensor(uint8_t pin) : dht_(pin, DHT22) {
}

void TemperatureSensor::begin() {
    dht_.begin();
}

std::optional<float> TemperatureSensor::read() {
    const float celsius = dht_.readTemperature();
    if (isnan(celsius)) {
        return std::nullopt;
    }

    return celsius;
}
