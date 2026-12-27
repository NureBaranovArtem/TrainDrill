#include "hw/Button.h"

namespace {
constexpr uint32_t DEBOUNCE_MS = 50;
}

Button::Button(uint8_t pin) : pin_(pin) {
}

void Button::begin() {
    pinMode(pin_, INPUT_PULLUP);
    isDown_ = digitalRead(pin_) == LOW;
    attachInterruptArg(digitalPinToInterrupt(pin_), onEdge, this, CHANGE);
}

bool Button::takePress(uint32_t& pressedAt) {
    if (!pressed_) {
        return false;
    }

    pressedAt = pressedAt_;
    pressed_ = false;
    return true;
}

// While the contact bounces, only the level after the last edge is reliable. It tells whether
// the button was already down, so the bounce of a release never counts as a new press.
void ARDUINO_ISR_ATTR Button::onEdge(void* button) {
    auto* self = static_cast<Button*>(button);
    const uint32_t now = millis();
    const bool isBounce = now - self->lastEdgeAt_ < DEBOUNCE_MS;
    const bool wasDown = self->isDown_;
    self->lastEdgeAt_ = now;
    self->isDown_ = digitalRead(self->pin_) == LOW;

    if (!isBounce && !wasDown && !self->pressed_) {
        self->pressedAt_ = now;
        self->pressed_ = true;
    }
}
