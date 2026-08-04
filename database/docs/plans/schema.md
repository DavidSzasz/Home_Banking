# Database Schema

The Database schema migration was performed from the backend(c#.NET) repository layer.
---

## Tables
### Account
- It stores informations about user accounts.

### Email
- It stores the emails of user.

### OfficialDocument
- It stores the official document of user.

### Phone
- It stores the phone numbers of user.

### ResidentialAddress
- It stores the residential addresses of user.

### Transaction
- It stores the transactions of user.

### User
- It stores the personal informations about user.


## Relationships
### Account
- `User`(parent)

### Email
- `User`(parent)

### OfficialDocument
- `User`(parent)

### Phone
- `User`(parent)

### ResidentialAddress
- `User`(parent)

### Transaction
- `Account`(parent)

### User
- `Account`(1:N)
- `Email`(1:N)
- `OfficialDocument`(1:N)
- `Phone`(1:N)
- `ResidentialAddress`(1:N)