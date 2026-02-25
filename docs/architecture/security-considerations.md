# Security in Event-Driven Architecture

Security must be applied at multiple layers:

- Identity (Managed Identity / RBAC)
- Transport encryption (TLS)
- Network isolation (Private endpoints)
- Message validation
- Data protection (PII handling)

---

## Secure Messaging Principles

- Least privilege access
- Encrypt in transit
- Avoid logging sensitive payload data
- Validate schema at consumer boundary
- Protect replay endpoints

---

Security is an architectural responsibility, not an afterthought.