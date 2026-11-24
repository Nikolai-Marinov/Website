
import React, { useState } from "react";
import { Eye, EyeOff } from "lucide-react";
import "./Fon.css";
import { registerParent, loginParent } from "./api.js";

export default function RegisterPage({ onRegisterSuccess, onBack }) {
  const [parentName, setParentName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [error, setError] = useState("");
  const [errors, setErrors] = useState([]);
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (event) => {
    event.preventDefault();
    setError("");
    setErrors([]);

    if (password !== confirmPassword) {
      setError("Паролите не съвпадат.");
      return;
    }

    setLoading(true);

    try {
      await registerParent(parentName, email, password);

      // Log in immediately after successful registration.
      const data = await loginParent(email, password);

      if (!data.accessToken) {
        throw new Error(
          "Профилът е създаден, но не беше получен токен за достъп."
        );
      }

      sessionStorage.setItem("accessToken", data.accessToken);
      sessionStorage.setItem("parentEmail", email);

      if (onRegisterSuccess) {
        onRegisterSuccess({
          email,
          accessToken: data.accessToken,
          tokenType: data.tokenType,
          expiresIn: data.expiresIn,
        });
      }
    } catch (err) {
      console.error("Registration error:", err);

      const messages = err.message
        .split(/(?<=\.)\s+/)
        .filter(Boolean);

      setErrors(messages);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="Background">
      <h1 id="zaglavie">Детско здраве</h1>

      <div className="login-card">
        <h2>Създаване на родителски профил</h2>

        <form onSubmit={handleSubmit}>
          <label htmlFor="parent-name">Име на родителя</label>
          <input
            id="parent-name"
            type="text"
            value={parentName}
            onChange={(e) => setParentName(e.target.value)}
            placeholder="Въведете име и фамилия"
            maxLength={120}
            autoComplete="name"
            required
          />

          <label htmlFor="register-email">Имейл</label>
          <input
            id="register-email"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            placeholder="Въведете имейла си"
            required
          />

          <label htmlFor="register-password">Парола</label>
          <div className="password-field">
            <input
              id="register-password"
              type={showPassword ? "text" : "password"}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Създайте парола"
              required
            />
            <button
              className="password-toggle"
              type="button"
              aria-label={showPassword ? "Скрий паролата" : "Покажи паролата"}
              aria-pressed={showPassword}
              onClick={() => setShowPassword((visible) => !visible)}
            >
              {showPassword ? <EyeOff size={20} /> : <Eye size={20} />}
            </button>
          </div>

          <label htmlFor="confirm-password">Потвърдете паролата</label>
          <div className="password-field">
            <input
              id="confirm-password"
              type={showConfirmPassword ? "text" : "password"}
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="Въведете паролата отново"
              required
            />
            <button
              className="password-toggle"
              type="button"
              aria-label={showConfirmPassword ? "Скрий паролата" : "Покажи паролата"}
              aria-pressed={showConfirmPassword}
              onClick={() => setShowConfirmPassword((visible) => !visible)}
            >
              {showConfirmPassword ? <EyeOff size={20} /> : <Eye size={20} />}
            </button>
          </div>

          {errors.length > 0 && (
            <div className="registration-errors" role="alert">
              <strong>Моля, поправете следното:</strong>
              <ul>
                {errors.map((message, index) => (
                  <li key={index}>{message}</li>
                ))}
              </ul>
            </div>
          )}

          {error && <p role="alert">{error}</p>}

          <button
            type="submit"
            className="login-btn"
            disabled={loading}
          >
            {loading ? "Създаване на профил..." : "Създай профил"}
          </button>
        </form>

        {onBack && (
          <p className="footer-text">
          Вече имате профил?{" "}
            <a
              href="#"
              onClick={(event) => {
                event.preventDefault();
                onBack();
              }}
            >
              Вход
            </a>
          </p>
        )}
      </div>
    </div>
  );
}
