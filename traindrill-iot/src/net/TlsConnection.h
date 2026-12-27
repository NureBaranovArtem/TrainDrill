#pragma once

#include <NetworkClientSecure.h>

/// TLS connection that checks the server against the public certificate authorities
/// and accepts only servers with an RSA certificate.
class TlsConnection : public NetworkClientSecure {
public:
    void begin();
};
