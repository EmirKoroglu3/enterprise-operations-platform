# Security Policy

## Supported Versions

| Version | Supported          |
| ------- | ------------------ |
| 0.1.x   | :white_check_mark: |

## Reporting a Vulnerability

**Please do not report security vulnerabilities through public GitHub issues.**

If you discover a security issue, report it privately to:

**security@your-org.example** (replace with your security contact)

Include:

- Description of the vulnerability and impact
- Steps to reproduce
- Affected version or commit hash
- Any proof-of-concept or suggested fix (optional)

We aim to acknowledge reports within **3 business days** and provide an initial assessment within **7 business days**.

## Secure Deployment

- Rotate all values from `.env.example` before production use (`Jwt__SecretKey`, database passwords, encryption keys).
- Never commit `.env`, credentials, or private keys.
- Use HTTPS, restrict CORS origins, and enable appropriate database/network isolation.
- Review [appsettings.json](src/EOP.Api/appsettings.json) and environment variable documentation in [README.md](README.md).

## Disclosure

We follow coordinated disclosure. We will credit reporters who wish to be acknowledged after a fix is released.
