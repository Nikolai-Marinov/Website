export const API_BASE_URL = (import.meta.env.VITE_API_URL || "http://localhost:8080").replace(/\/+$/, "");
const API_URL = API_BASE_URL;

export async function apiRequest(path, { token, ...options } = {}) {
  const isFormData = options.body instanceof FormData;

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      ...(!isFormData && options.body
        ? { "Content-Type": "application/json" }
        : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  });

  if (!response.ok) {
    const responseText = await response.text();
    let message = `Заявката не беше успешна (код ${response.status}).`;

    try {
      const data = JSON.parse(responseText);

      if (Array.isArray(data.errors)) {
        message = translateApiMessage(data.errors.join(" "));
      } else if (data.message) {
        message = translateApiMessage(data.message);
      } else if (data.title) {
        message = translateApiMessage(data.title);
      } else if (data.error) {
        message = translateApiMessage(data.error);
      } else if (responseText) {
        message = translateApiMessage(responseText);
      }
    } catch {
      if (responseText) {
        message = translateApiMessage(responseText);
      }
    }

    throw new Error(message);
  }

  if (response.status === 204) return null;

  return response.json();
}

function translateApiMessage(message) {
  const translations = {
    "Your session has expired. Please log in again.": "Сесията ви е изтекла. Моля, влезте отново.",
    "Email and password are required.": "Имейлът и паролата са задължителни.",
    "Birth date cannot be in the future.": "Датата на раждане не може да бъде в бъдещето.",
    "The account could not be assigned the Parent role.": "На профила не може да бъде зададена родителска роля.",
    "This email is already registered.": "Този имейл вече е регистриран.",
    "Wrong email or password.": "Грешен имейл или парола.",
    "Server error.": "Възникна грешка в сървъра. Опитайте отново.",
  };

  return translations[message] || message;
}

export async function registerParent(parentName, email, password) {
  return apiRequest("/api/account/register-parent", {
    method: "POST",
    body: JSON.stringify({ parentName, email, password }),
  });
}

export async function loginParent(email, password) {
  return apiRequest("/auth/login", {
    method: "POST",
    body: JSON.stringify({
      email,
      password,
      twoFactorCode: "",
      twoFactorRecoveryCode: "",
    }),
  });
}

export async function getMyBabies(token) {
  return apiRequest("/api/babies", { token });
}
