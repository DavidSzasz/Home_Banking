# Home_Banking

This is an online banking web project, it includes web pages where users can register and log in, they also can view their account balance, income, and expenses.

This project is primarily focused on a robust, secure, and scalable backend architecture.
---

## Demonstration

---

## Tools
 - git
 - github
 - github desktop
 - visual studio
 - c#
 - .NET
 - ASP.NET
 - EF
 - Postgresql
 - pgadmin4
 - swagger
---

## Features
### Regisztration
<details>
<summary><b> Controllers & Methods</b></summary>

* `UserController.cs`
  * `GetUserById()`
  * `CreateUser()`
</details>

<details>
<summary><b> Data</b></summary>

* `HomeBankingDbContext.cs`

</details>

<details>
<summary><b> Models</b></summary>

* `Account.cs`
* `Email.cs`
* `OfficialDocument.cs`
* `Phone.cs`
* `ResidentialAddress.cs`
* `User.cs`
</details>

<details>
<summary><b> Services & DTOs</b></summary>

* `PasswordHasher.cs`
* `TwooFA.cs`
* `DTOs/RegistrationDTO.cs`
</details>

### Login
<details>
<summary><b> Controllers & Methods</b></summary>

* `UserController.cs`
  * `GetQrCode()`
  * `Login()`
</details>

<details>
<summary><b> Data</b></summary>

* `HomeBankingDbContext.cs`

</details>

<details>
<summary><b> Models</b></summary>

* `Account.cs`
* `Email.cs`
* `User.cs`
</details>

<details>
<summary><b> Services & DTOs</b></summary>

* `TwooFA.cs`
* `DTOs/LoginDTO.cs`
</details>


## Installation & Setup

git clone [https://github.com/DavidSzasz/Home_Banking.git]
cd project-name

---

## Configuration



---

## Usage



---

## Testing



---

## Contributing



---

## 📄 License


