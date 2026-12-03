
import { useState } from "react";
import { Eye, EyeOff } from "lucide-react";
import shefkata from "./assets/shefkata.png";
import desi from "./assets/desi.jpg";
import "./Fon.css";
import { apiRequest, loginParent } from "./api";

export default function Login({ onSignInClick }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [resending, setResending] = useState(false);
  const [resendMessage, setResendMessage] = useState("");
  const [resendError, setResendError] = useState("");
  const [resettingPassword, setResettingPassword] = useState(false);
  const [resetMessage, setResetMessage] = useState("");
  const [resetError, setResetError] = useState("");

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
      sessionStorage.setItem("parentEmail", email);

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

  const resendConfirmation = async () => {
    setResending(true); setResendMessage(""); setResendError("");
    try {
      const result = await apiRequest("/api/account/resend-confirmation", {
        method: "POST",
        body: JSON.stringify({ email: email.trim() })
      });
      setResendMessage(result.message);
    } catch (err) {
      setResendError(err.message);
    } finally {
      setResending(false);
    }
  };

  const requestPasswordReset = async () => {
    setResettingPassword(true); setResetMessage(""); setResetError("");
    try {
      const result = await apiRequest("/api/account/request-password-reset", {
        method: "POST",
        body: JSON.stringify({ email: email.trim() })
      });
      setResetMessage(result.message);
    } catch (err) {
      setResetError(err.message);
    } finally {
      setResettingPassword(false);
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
          <button type="button" className="resend-confirmation-button" onClick={resendConfirmation} disabled={resending}>
            {resending ? "Изпращане…" : "Не получихте имейла за потвърждение? Изпратете отново"}
          </button>
          {resendError && <p className="resend-confirmation-error" role="alert">{resendError}</p>}
          {resendMessage && <p className="resend-confirmation-message" role="status">{resendMessage}</p>}
          <button type="button" className="resend-confirmation-button" onClick={requestPasswordReset} disabled={resettingPassword}>
            {resettingPassword ? "Изпращане…" : "Забравена парола? Изпратете връзка за смяна"}
          </button>
          {resetError && <p className="resend-confirmation-error" role="alert">{resetError}</p>}
          {resetMessage && <p className="resend-confirmation-message" role="status">{resetMessage}</p>}
        </form>

      </div>
    </div>
  );
}
