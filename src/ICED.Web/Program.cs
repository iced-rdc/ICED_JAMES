
using ICED.Web.Components;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURATION DES SERVICES
// ==========================================

builder.Services.AddRazorComponents();

var app = builder.Build();

// ==========================================
// CONFIGURATION DE L'APPLICATION
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// ==========================================
// API : FORMULAIRE DE CONTACT ICED
// ==========================================

app.MapPost("/api/contact", async (
    ContactRequest? request,
    IConfiguration config,
    ILogger<Program> logger,
    IWebHostEnvironment environment) =>
{
    // 1. Vérification des données reçues

    if (request == null ||
        string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new
        {
            success = false,
            message = "Veuillez remplir tous les champs obligatoires."
        });
    }

    // 2. Nettoyage des données

    string name = request.Name.Trim();
    string email = request.Email.Trim();
    string subject = (request.Subject ?? "").Trim();
    string messageText = request.Message.Trim();

    // 3. Vérification des longueurs

    if (name.Length > 150 ||
        email.Length > 254 ||
        subject.Length > 200 ||
        messageText.Length > 10000)
    {
        return Results.BadRequest(new
        {
            success = false,
            message = "Certains champs dépassent la longueur autorisée."
        });
    }

    // 4. Validation de l'adresse du visiteur

    if (!MailboxAddress.TryParse(email, out var visitorEmail) ||
        visitorEmail.Address != email)
    {
        return Results.BadRequest(new
        {
            success = false,
            message = "Veuillez saisir une adresse e-mail valide."
        });
    }

    // 5. Récupération des paramètres Gmail

    string smtpUser =
        (config["Email:SmtpUser"] ?? "").Trim();

    string smtpPassword =
        (config["Email:SmtpAppPassword"] ?? "")
        .Replace(" ", "")
        .Replace("\r", "")
        .Replace("\n", "")
        .Trim();

    if (string.IsNullOrWhiteSpace(smtpUser) ||
        string.IsNullOrWhiteSpace(smtpPassword))
    {
        logger.LogError("Configuration SMTP ICED manquante.");

        return Results.Problem(
            title: "Service e-mail indisponible",
            detail: "Le service e-mail ICED n'est pas configuré.",
            statusCode: 503
        );
    }

    if (!MailboxAddress.TryParse(smtpUser, out var senderEmail) ||
        !string.Equals(
            senderEmail.Address,
            smtpUser,
            StringComparison.OrdinalIgnoreCase))
    {
        logger.LogError("Adresse expéditeur SMTP invalide.");

        return Results.Problem(
            title: "Configuration SMTP incorrecte",
            detail: "L'adresse e-mail du service ICED est invalide.",
            statusCode: 500
        );
    }

    // 6. Création et envoi du message

    try
    {
        var emailMessage = new MimeMessage();

        emailMessage.From.Add(
            new MailboxAddress("ICED - Site officiel", senderEmail.Address)
        );

        emailMessage.To.Add(
            MailboxAddress.Parse("iced2026mulungwishi@gmail.com")
        );

        // Permet de répondre directement au visiteur
        emailMessage.ReplyTo.Add(visitorEmail);

        emailMessage.Subject = "ICED - " +
            (string.IsNullOrWhiteSpace(subject)
                ? "Nouveau message"
                : subject);

        var bodyBuilder = new BodyBuilder();

        bodyBuilder.TextBody =
            "==========================================\n" +
            "       NOUVEAU MESSAGE DEPUIS ICED\n" +
            "==========================================\n\n" +
            "Nom : " + name + "\n" +
            "E-mail : " + visitorEmail.Address + "\n" +
            "Sujet : " + subject + "\n\n" +
            "Message :\n" +
            messageText + "\n\n" +
            "==========================================\n" +
            "Message envoyé depuis le site officiel ICED.\n";

        emailMessage.Body = bodyBuilder.ToMessageBody();

        // 7. Connexion sécurisée à Gmail avec STARTTLS

        using var smtp = new SmtpClient();

        smtp.Timeout = 30000;

        await smtp.ConnectAsync(
            "smtp.gmail.com",
            587,
            SecureSocketOptions.StartTls
        );

        // 8. Authentification Gmail

        await smtp.AuthenticateAsync(
            senderEmail.Address,
            smtpPassword
        );

        // 9. Envoi du message

        await smtp.SendAsync(emailMessage);

        await smtp.DisconnectAsync(true);

        logger.LogInformation(
            "Message ICED envoyé avec succès. Adresse du visiteur : {Email}",
            visitorEmail.Address
        );

        return Results.Ok(new
        {
            success = true,
            message = "Votre message a été envoyé avec succès. Merci de contacter ICED !"
        });
    }
    catch (MailKit.Security.AuthenticationException ex)
    {
        logger.LogError(
            ex,
            "Échec de l'authentification Gmail pour ICED."
        );

        return Results.Problem(
            title: "Authentification Gmail refusée",
            detail: environment.IsDevelopment()
                ? "Gmail a refusé l'authentification. Vérifiez le mot de passe d'application et les paramètres du compte."
                : "Le service e-mail est temporairement indisponible. Contactez-nous sur WhatsApp.",
            statusCode: 502
        );
    }
    catch (MailKit.Net.Smtp.SmtpCommandException ex)
    {
        logger.LogError(
            ex,
            "Gmail a refusé une commande SMTP. Statut : {Status}",
            ex.StatusCode
        );

        return Results.Problem(
            title: "Gmail a refusé l'envoi",
            detail: environment.IsDevelopment()
                ? ex.Message
                : "Gmail n'a pas accepté le message. Veuillez réessayer plus tard.",
            statusCode: 502
        );
    }
    catch (MailKit.Net.Smtp.SmtpProtocolException ex)
    {
        logger.LogError(
            ex,
            "Erreur de protocole SMTP pendant l'envoi ICED."
        );

        return Results.Problem(
            title: "Erreur de communication Gmail",
            detail: environment.IsDevelopment()
                ? ex.Message
                : "La communication avec le service e-mail a échoué.",
            statusCode: 502
        );
    }
    catch (Exception ex)
    {
        logger.LogError(
            ex,
            "Erreur inattendue pendant l'envoi du message ICED."
        );

        return Results.Problem(
            title: "Erreur interne",
            detail: environment.IsDevelopment()
                ? ex.Message
                : "Une erreur est survenue. Veuillez réessayer plus tard.",
            statusCode: 500
        );
    }
});

// ==========================================
// APPLICATION BLAZOR
// ==========================================

app.MapRazorComponents<App>();

// ==========================================
// DEMARRAGE
// ==========================================

app.Run();

// ==========================================
// MODELE DU FORMULAIRE
// ==========================================

public record ContactRequest(
    string? Name,
    string? Email,
    string? Subject,
    string? Message
);
