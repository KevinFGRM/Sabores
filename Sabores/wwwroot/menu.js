document.addEventListener('DOMContentLoaded', function () {
    const enlacesMenu = document.querySelectorAll('.menu-paises a');

        enlacesMenu.forEach(enlace => {
            enlace.addEventListener('click', function (e) {
                e.preventDefault();

                const objetivoId = this.hash;
                const objetivoSeccion = document.querySelector(objetivoId);

                if (objetivoSeccion) {
                    enlacesMenu.forEach(enl => enl.classList.remove('activo'));

                    this.classList.add('activo');

                    window.scrollTo({
                        top: objetivoSeccion.offsetTop - 140,
                        behavior: 'smooth'
                    });
                }
            });
        });

    window.addEventListener('scroll', function () {
        let seccionActual = '';
        const secciones = document.querySelectorAll('.seccion-pais');

        secciones.forEach(seccion => {
            const seccionTop = seccion.offsetTop - 100;
            const seccionAltura = seccion.clientHeight;

            if (scrollY >= seccionTop && scrollY < seccionTop + seccionAltura) {
                seccionActual = seccion.getAttribute('id');
            }
        });

        enlacesMenu.forEach(enlace => {
            enlace.classList.remove('activo');
            if (enlace.hash === '#' + seccionActual) {
                enlace.classList.add('activo');
            }
        });
    });
});