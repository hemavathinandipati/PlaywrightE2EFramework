
# 🧪 Playwright E2E Testing Framework – Practice Software Testing

## 📌 Project Overview
This project is an **end-to-end test automation framework** built using:

- **Playwright (.NET)**
- **NUnit**
- **Page Object Model (POM)** design pattern

It automates and validates key user flows of the **Practice Software Testing** application in both:
- ✅ Normal environment
- ❌ Buggy environment

---

## 🚀 Features

- UI automation using Playwright
- Clean Page Object Model structure
- Environment-based execution (`Normal` / `Buggy`)
- Robust locator strategies
- Automated validation of:
  - Login
  - Product browsing
  - Cart functionality
  - Checkout flow
  - Filters & search

---

## 🧱 Project Structure

```
SampleTest/
│
├── Core/
│   └── Base/            # Base test setup
│
├── Pages/               # Page Object classes
├── Components/          # Reusable UI components
├── Tests/               # Test cases
├── Utilities/           # Config & helpers
│
└── docs/
    └── bug-report.md    # Documented bugs (Buggy env)
```

---

## ⚙️ Setup Instructions

### 1. Install dependencies
```
dotnet restore
```

### 2. Install Playwright browsers
```
pwsh bin/Debug/net8.0/playwright.ps1 install
```

---

## ▶️ Running Tests

### Run all tests
```
dotnet test
```

### Run specific test
```
dotnet test --filter "TestName"
```

### Run against Buggy environment
```
$env:TEST_ENV="Buggy"
dotnet test
```

---

## 🌍 Environments

| Environment | URL |
|------------|-----|
| Normal | https://practicesoftwaretesting.com/ |
| Buggy | https://with-bugs.practicesoftwaretesting.com/ |

---

## 🐞 Known Issues (Buggy Environment)

See: `docs/bug-report.md`

Includes:
- Login form not rendering
- Cart count issues
- Navigation bugs
- Checkout flow failures
- UI inconsistencies

---

## 🧠 Design Patterns Used

- Page Object Model (POM)
- Component-based abstraction
- Separation of concerns

---

## 📈 Future Improvements

- CI/CD integration (GitHub Actions / Azure DevOps)
- Test reporting (Allure / HTML reports)
- Parallel execution
- API test coverage

---

## 🏷️ Suggested Project Names

Instead of `SampleTest`, consider:

- **PlaywrightE2EFramework**
- **PracticeSoftwareTesting-Automation**
- **Playwright-NUnit-Automation**
- **ECommerceTestAutomation**
- **QA-Automation-Playwright-Demo**

👉 Recommended:
**`PlaywrightE2EFramework`** (clean & professional)

---

## 🙌 Author

Your Name
