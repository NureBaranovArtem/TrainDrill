#include "net/TlsConnection.h"

#include <esp_crt_bundle.h>

namespace {
constexpr unsigned long HANDSHAKE_TIMEOUT_SECONDS = 30;

// Checking an ECDSA chain takes the simulated ESP32 over 15 s, and the server gives up. RSA is much faster.
constexpr int RSA_CIPHER_SUITES[] = {
    MBEDTLS_TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256,
    MBEDTLS_TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384,
    0
};

esp_err_t configureTls(void* config) {
    mbedtls_ssl_conf_ciphersuites(static_cast<mbedtls_ssl_config*>(config), RSA_CIPHER_SUITES);
    return esp_crt_bundle_attach(config);
}
}

void TlsConnection::begin() {
    setHandshakeTimeout(HANDSHAKE_TIMEOUT_SECONDS);
    useBuiltinCACertBundle();
    sslclient->bundle_attach_cb = configureTls;
}
