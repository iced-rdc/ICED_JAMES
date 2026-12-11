
(() => {
    'use strict';

    // ==========================================
    // CONFIGURATION GENERALE
    // ==========================================

    const reduceMotion = window.matchMedia(
        '(prefers-reduced-motion: reduce)'
    ).matches;

    // ==========================================
    // ANIMATIONS AU DEFILEMENT
    // ==========================================

    const revealItems = document.querySelectorAll('.reveal');

    if ('IntersectionObserver' in window && !reduceMotion) {

        const observer = new IntersectionObserver(
            (entries, currentObserver) => {

                entries.forEach(entry => {

                    if (entry.isIntersecting) {

                        entry.target.classList.add('is-visible');

                        currentObserver.unobserve(entry.target);
                    }
                });
            },
            {
                threshold: 0.12,
                rootMargin: '0px 0px -35px 0px'
            }
        );

        revealItems.forEach(item => {
            observer.observe(item);
        });

    } else {

        revealItems.forEach(item => {
            item.classList.add('is-visible');
        });
    }

    // ==========================================
    // EFFET LUMINEUX DU CURSEUR
    // ==========================================

    const glow = document.querySelector('.cursor-glow');

    if (
        glow &&
        window.matchMedia('(pointer:fine)').matches &&
        !reduceMotion
    ) {

        window.addEventListener('pointermove', event => {

            glow.style.left = `${event.clientX}px`;
            glow.style.top = `${event.clientY}px`;
            glow.style.opacity = '1';

        }, { passive: true });

        document.addEventListener('pointerleave', () => {
            glow.style.opacity = '0';
        });
    }

    // ==========================================
    // MENU DE NAVIGATION MOBILE
    // ==========================================

    const menuButton = document.getElementById('menuToggle');
    const navigation = document.getElementById('mainNav');

    function closeMobileMenu() {

        if (!navigation) return;

        navigation.classList.remove('open');

        menuButton?.setAttribute('aria-expanded', 'false');
    }

    menuButton?.addEventListener('click', () => {

        if (!navigation) return;

        const opened = navigation.classList.toggle('open');

        menuButton.setAttribute(
            'aria-expanded',
            opened ? 'true' : 'false'
        );
    });

    document.addEventListener('click', event => {

        if (!(event.target instanceof Element)) return;

        const link = event.target.closest('#mainNav a');

        if (link) {
            closeMobileMenu();
        }
    });

    // ==========================================
    // FORMULAIRE DE CONTACT ICED
    // ==========================================

    const contactForm = document.getElementById('contactForm');

    if (contactForm) {

        const button = contactForm.querySelector(
            'button[type="submit"]'
        );

        const note = document.getElementById('formNote');

        if (button && note) {

            // Accessibilité du message de retour
            note.setAttribute('role', 'status');
            note.setAttribute('aria-live', 'polite');

            contactForm.addEventListener('submit', async event => {

                event.preventDefault();

                if (button.disabled) return;

                const nameField =
                    contactForm.elements.namedItem('name');

                const emailField =
                    contactForm.elements.namedItem('email');

                const subjectField =
                    contactForm.elements.namedItem('subject');

                const messageField =
                    contactForm.elements.namedItem('message');

                // Vérification de l'existence des champs
                if (
                    !nameField ||
                    !emailField ||
                    !subjectField ||
                    !messageField
                ) {

                    note.textContent =
                        'Erreur : certains champs du formulaire sont introuvables.';

                    note.classList.add('form-note-warning');

                    return;
                }

                // Récupération des données
                const data = {

                    name: nameField.value.trim(),

                    email: emailField.value.trim(),

                    subject: subjectField.value.trim(),

                    message: messageField.value.trim()
                };

                // Vérification des champs obligatoires
                if (!data.name || !data.email || !data.message) {

                    note.textContent =
                        'Veuillez remplir tous les champs obligatoires.';

                    note.classList.add('form-note-warning');

                    return;
                }

                // Vérification simple de l'adresse e-mail
                const emailPattern =
                    /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

                if (!emailPattern.test(data.email)) {

                    note.textContent =
                        'Veuillez saisir une adresse e-mail valide.';

                    note.classList.add('form-note-warning');

                    return;
                }

                // Sauvegarde de l'état initial du bouton
                const originalText = button.innerHTML;

                // Désactivation pendant l'envoi
                button.disabled = true;
                button.textContent = 'Envoi en cours...';

                note.textContent =
                    'Transmission de votre message à ICED...';

                note.classList.remove('form-note-warning');
                note.style.color = '';

                try {

                    // Communication avec l'API ASP.NET Core
                    const response = await fetch('/api/contact', {

                        method: 'POST',

                        headers: {
                            'Content-Type': 'application/json',
                            'Accept': 'application/json'
                        },

                        body: JSON.stringify(data)
                    });

                    // Lecture sécurisée de la réponse
                    const responseText = await response.text();

                    let result = {};

                    try {

                        result = responseText
                            ? JSON.parse(responseText)
                            : {};

                    } catch {

                        result = {};
                    }

                    // Gestion des erreurs du serveur
                    if (!response.ok) {

                        const errorMessage =
                            result.detail ||
                            result.message ||
                            `Erreur du serveur : ${response.status}`;

                        throw new Error(errorMessage);
                    }

                    // Vérification de la réussite
                    if (result.success !== true) {

                        throw new Error(
                            result.message ||
                            'Le serveur n’a pas confirmé l’envoi.'
                        );
                    }

                    // Confirmation de l'envoi
                    note.textContent =
                        result.message ||
                        'Votre message a été envoyé avec succès.';

                    note.style.color = '#16a34a';

                    note.classList.remove('form-note-warning');

                    // Réinitialisation du formulaire
                    contactForm.reset();

                } catch (error) {

                    console.error(
                        'Erreur formulaire ICED :',
                        error
                    );

                    note.textContent =
                        error.message ||
                        'Impossible d’envoyer votre message. Contactez-nous sur WhatsApp.';

                    note.classList.add('form-note-warning');

                } finally {

                    // Réactivation du bouton
                    button.disabled = false;

                    button.innerHTML = originalText;
                }
            });
        }
    }

})();
