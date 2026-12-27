#pragma once

#include <Arduino.h>

/// Confirmation button between the pin and ground. An interrupt stores the time of the press,
/// so the reaction time stays exact while a request blocks the main loop.
class Button {
public:
    explicit Button(uint8_t pin);

    void begin();

    /// Returns true once per press and sets the time of the press.
    bool takePress(uint32_t& pressedAt);

private:
    static void onEdge(void* button);

    const uint8_t pin_;
    volatile uint32_t lastEdgeAt_ = 0;
    volatile uint32_t pressedAt_ = 0;
    volatile bool isDown_ = false;
    volatile bool pressed_ = false;
};
