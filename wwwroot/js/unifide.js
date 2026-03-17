/* ============================================================
   Archivo: wwwroot/js/unifide.js
   Descripción: JavaScript principal del sistema UniFidé.
                Maneja interactividad global: navbar, animaciones,
                tooltips y comportamientos comunes.
   ============================================================ */

(function () {
    'use strict';

    // -------------------------------------------------------
    // Inicialización al cargar el DOM
    // -------------------------------------------------------
    document.addEventListener('DOMContentLoaded', function () {
        iniciarNavbarActivo();
        iniciarAnimacionesEntrada();
        iniciarTooltips();
    });

    // -------------------------------------------------------
    // Marca el elemento activo del navbar según la ruta actual
    // -------------------------------------------------------
    function iniciarNavbarActivo() {
        const rutaActual = window.location.pathname.toLowerCase();
        document.querySelectorAll('.unifide-navbar-menu li a').forEach(function (enlace) {
            const href = enlace.getAttribute('href')?.toLowerCase();
            if (href && rutaActual.startsWith(href) && href !== '/') {
                enlace.classList.add('active');
            }
        });
    }

    // -------------------------------------------------------
    // Animaciones de entrada suaves para las tarjetas
    // -------------------------------------------------------
    function iniciarAnimacionesEntrada() {
        const tarjetas = document.querySelectorAll('.metrica-card, .kpi-card, .curso-card, .opcion-matricula-card, .carrera-card-item .card-base');

        if ('IntersectionObserver' in window) {
            const observer = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry, index) {
                    if (entry.isIntersecting) {
                        setTimeout(function () {
                            entry.target.style.opacity = '1';
                            entry.target.style.transform = 'translateY(0)';
                        }, index * 60);
                        observer.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.1 });

            tarjetas.forEach(function (tarjeta) {
                tarjeta.style.opacity = '0';
                tarjeta.style.transform = 'translateY(14px)';
                tarjeta.style.transition = 'opacity 0.35s ease, transform 0.35s ease';
                observer.observe(tarjeta);
            });
        }
    }

    // -------------------------------------------------------
    // Inicializa tooltips de Bootstrap si existen
    // -------------------------------------------------------
    function iniciarTooltips() {
        if (typeof bootstrap !== 'undefined') {
            document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
                new bootstrap.Tooltip(el);
            });
        }
    }

    // -------------------------------------------------------
    // Utilidad: Formato de moneda colones
    // -------------------------------------------------------
    window.formatearColones = function (valor) {
        return '₡' + Number(valor).toLocaleString('es-CR');
    };

    // -------------------------------------------------------
    // Utilidad: Formato número de tarjeta en grupos de 4
    // -------------------------------------------------------
    window.formatearNumeroTarjeta = function (input) {
        let v = input.value.replace(/\D/g, '').substring(0, 16);
        v = v.replace(/(\d{4})(?=\d)/g, '$1 ');
        input.value = v.trim();
    };

    // -------------------------------------------------------
    // Toggle de visibilidad de campo contraseña
    // -------------------------------------------------------
    window.toggleVisibilidadContrasena = function (idCampo, idIcono) {
        const campo = document.getElementById(idCampo);
        const icono = document.getElementById(idIcono);
        if (!campo) return;
        if (campo.type === 'password') {
            campo.type = 'text';
            if (icono) icono.className = 'bi bi-eye-slash';
        } else {
            campo.type = 'password';
            if (icono) icono.className = 'bi bi-eye';
        }
    };

    // -------------------------------------------------------
    // Confirmación de acciones destructivas
    // -------------------------------------------------------
    document.querySelectorAll('[data-confirmar]').forEach(function (el) {
        el.addEventListener('click', function (e) {
            const mensaje = el.dataset.confirmar || '¿Estás seguro de esta acción?';
            if (!confirm(mensaje)) {
                e.preventDefault();
            }
        });
    });

    // -------------------------------------------------------
    // Auto-ocultar alertas de Bootstrap después de 5 segundos
    // -------------------------------------------------------
    document.querySelectorAll('.alert.alert-success, .alert.alert-info').forEach(function (alerta) {
        setTimeout(function () {
            alerta.style.transition = 'opacity 0.5s ease';
            alerta.style.opacity = '0';
            setTimeout(function () { alerta.remove(); }, 500);
        }, 5000);
    });

    // -------------------------------------------------------
    // Indicador de carga en formularios de envío
    // -------------------------------------------------------
    document.querySelectorAll('form[data-loading]').forEach(function (form) {
        form.addEventListener('submit', function () {
            const btn = form.querySelector('button[type="submit"]');
            if (btn) {
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Procesando...';
                btn.disabled = true;
            }
        });
    });

})();
