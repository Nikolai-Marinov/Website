function doPost(e) {
  try {
    const input = JSON.parse((e.postData && e.postData.contents) || "{}");
    const expectedSecret = PropertiesService.getScriptProperties().getProperty("EMAIL_SCRIPT_SECRET");

    if (!expectedSecret || input.secret !== expectedSecret) {
      return jsonResponse({ ok: false, error: "Unauthorized" });
    }

    const recipient = String(input.to || "").trim();
    const subject = String(input.subject || "");
    const textBody = String(input.textBody || "");
    const htmlBody = String(input.htmlBody || "");
    const senderName = String(input.senderName || "Детско здраве").slice(0, 100);

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(recipient) || !subject || (!textBody && !htmlBody)) {
      return jsonResponse({ ok: false, error: "Invalid email request" });
    }

    GmailApp.sendEmail(recipient, subject, textBody || "Отворете това съобщение в HTML съвместим имейл клиент.", {
      htmlBody: htmlBody || undefined,
      name: senderName
    });

    return jsonResponse({ ok: true });
  } catch (error) {
    console.error(error);
    return jsonResponse({ ok: false, error: "Email could not be sent" });
  }
}

function jsonResponse(value) {
  return ContentService
    .createTextOutput(JSON.stringify(value))
    .setMimeType(ContentService.MimeType.JSON);
}
