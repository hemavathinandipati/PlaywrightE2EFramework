# 🐞 Bug Report – Practice Software Testing (Buggy Environment)

**Environment:** Buggy (https://with-bugs.practicesoftwaretesting.com/)  
**Test Framework:** Playwright + NUnit  

---

## 🔴 Critical Functional Failures

### Home / Product Listing
- Products not loading on Home page
- Home redirects incorrectly to Contact page
- Category filter (Hand Tools) missing

### Cart Issues
- Adding same product does NOT increase cart count (stays 1)
- Removing item does NOT update UI

### Checkout
- Full checkout flow blocked due to login/navigation failures

---

## 🔴 Authentication Failures

- Login page loads but email field (#email) not found in DOM
- All login-related tests failing:
  - ValidCredentials_ShouldLoginSuccessfully
  - InvalidCredentials_ShouldDisplayErrorMessage
  - Login persistence & logout scenarios
  - Order history access

**Impact:** Entire authentication system unusable

---

## 🟠 Navigation Issue

- Clicking Home redirects to Contact page instead of product listing

---

## 🟡 UI / UX Issues

- Search button typo: "Serch"
- Search icon missing
- "Contact" spelling incorrect
- "Sort" spelling incorrect

---

## 🚨 Overall Assessment

System is **not stable**:
- Core flows broken (Login, Cart, Checkout)
- Navigation unreliable
- Multiple UI defects

---

## ✅ Recommendation

1. Fix login page rendering first
2. Fix navigation routing (Home → Products)
3. Fix cart update logic
4. Address UI issues after functional fixes
