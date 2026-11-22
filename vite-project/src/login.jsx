
import { useState } from "react";
import { Eye, EyeOff } from "lucide-react";
import shefkata from "./assets/shefkata.png";
import desi from "./assets/desi.jpg";
import "./Fon.css";
import { loginParent } from "./api";

export default function Login({ onSignUpClick, onSignInClick }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSignUp = (e) => {
    e.preventDefault();
    onSignUpClick();
  };

  const handleSignIn = async (e) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      const data = await loginParent(email, password);

      if (!data.accessToken) {
        setError("Входът беше успешен, но не беше получен токен за достъп.");
        return;
      }

      // Save the token for authenticated API requests.
      sessionStorage.setItem("accessToken", data.accessToken);

      // Pass the authenticated user data up to App.
      if (onSignInClick) {
        onSignInClick({
          email,
          accessToken: data.accessToken,
          tokenType: data.tokenType,
          expiresIn: data.expiresIn,
        });
      }
    } catch (err) {
      console.error("Login error:", err);
      setError("Неуспешен вход. Проверете имейла и паролата си.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="Background">
      <h1 id="zaglavie">Детско здраве</h1>
      <img id="shefkata" src={shefkata} alt="" />
      <img id="desi" src={desi} alt="" />

      <div className="login-card">
        <h2>Вход</h2>

        <form onSubmit={handleSignIn}>
          <div className="input-group">
            <label htmlFor="email">Имейл</label>
            <input
              type="email"
              id="email"
              placeholder="Въведете имейла си"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div className="input-group">
            <label htmlFor="password">Парола</label>
            <div className="password-field">
              <input
                type={showPassword ? "text" : "password"}
                id="password"
                placeholder="Въведете паролата си"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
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
          </div>

          {error && <p style={{ color: "red" }}>{error}</p>}

          <button type="submit" className="login-btn" disabled={loading}>
            {loading ? "Влизане..." : "Вход"}
          </button>
        </form>

        <p className="footer-text">
          Нямате профил?{" "}
          <a href="#" onClick={handleSignUp}>
            Регистрация
          </a>
        </p>
      </div>
    </div>
  );
}
