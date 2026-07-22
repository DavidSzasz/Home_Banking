# Goal

Implement the business logic into the backend, separated from API.

# Process

### 1.Authentication
* `2fa`(TOTP - Google Authenticator)
- `Controller` give the id to `Services` -> `Services` generate the secretkey, and encode it to a base32 string -> create an URI, and it will generate a qr code for the user.

* Require `re-authentication` after a 5-minute period of inactivity.

### 2.Authorization
* `Admin` or `User`.
* User actions and user access.

### 3.Tranzactions and verification
* 
* 

### 4. 
*  ``  ``  
* ``
### 5. 

