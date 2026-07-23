// =================================================
// YURA OVERTIME APP - ALERTAS
// =================================================

// CONFIRMACION GENERICA

function confirmar(opciones, callback) {
    Swal.fire({
        title: opciones.titulo,
        html: opciones.mensaje,
        icon: opciones.icono == "question",

        showCancelButton: true,
        confirmButtonText: opciones.confirmar ?? "Aceptar",
        cancelButtonText: opciones.cancelar ?? "Cancelar",
        confirmButtonColor: "#28a745",
        cancelButtonColor: "#6c757d",
        reverseButtons: true,
        allowOutsideClick: false,
        allowEscapeKey: false,
    }).then((result) => {
        if (result.isConfirmed) {
            callback();
        }
    });
}


// Exito

function alertaExito(mensaje) {
    Swal.fire({
        icon: "Success",
        title: "Operacion realizada",
        text: mensaje,
        confirmButtonColor: "#28a745"
    });
}


// ERROR

function alertaError(mensaje) {
        Swal.fire({
        icon: "error",
        title: "Ocurrio un problema...",
        text: mensaje,
        confirmButtonColor: "#dc3545"
    });

}

// CARGANDO
function mostrarCarga(mensaje = "PROCESANDO INFORMACION...") {

    Swal.fire({
        title: "YURA OVERTIME APP",
        text: mensaje,
        allowOutsideClick: false,
        allowEscapeKey: false,
        didOpen: () => {
            Swal.showLoading()
        }
    });
}
// SUBIR ARCHIVO EMPLEADO | ASISTENTE
function confirmarEnvioArchivo(form) {

    confirmar({

        titulo: "Enviar archivo",

        mensaje: `
            <div style="text-align:left">

                <p>
                    El archivo será enviado al
                    <b>Gerente Mexicano</b> para su revisión.
                </p>

                <hr>

                <p style="color:#d35400">

                    Antes de continuar verifique que:

                </p>

                <ul style="text-align:left">

                    <li>El archivo sea el correcto.</li>

                    <li>Los empleados sean los correctos.</li>

                    <li>Las horas extra sean correctas.</li>

                    <li>No existan registros duplicados.</li>

                </ul>

            </div>
        `,

        icono: "question",

        confirmar: "Sí, enviar"

    }, () => {

        mostrarCarga("Procesando archivo...");

        form.submit();

    });

}

// APROBAR MEXICANO
// ==========================================
// APROBAR TODO MX
// ==========================================
function confirmarAprobarTodo(form, boton) {

    confirmar({

        titulo: "Aprobar todos los registros",

        mensaje: `
            <p>
                Se aprobarán <b>todos los registros pendientes</b>
                y serán enviados al Gerente Coreano.
            </p>
        `,

        icono: "question",

        confirmar: "Sí, aprobar todo"

    }, () => {

        mostrarCarga("Aprobando registros...");

        form.action = boton.getAttribute("formaction");

        form.submit();

    });

}


// ==========================================
// APROBAR SELECCIONADOS
// ==========================================
function confirmarAprobarSeleccionados(form, boton) {

    const seleccionados =
        document.querySelectorAll('.checkItem:checked').length;

    if (seleccionados === 0) {

        alertaError("Seleccione al menos un registro.");

        return;

    }

    confirmar({

        titulo: "Aprobar registros",

        mensaje: `
            <p>

                Se aprobarán
                <b>${seleccionados}</b>
                registros.

            </p>

            <p>

                Todos serán enviados al
                Gerente Coreano.

            </p>
        `,

        icono: "question",

        confirmar: "Sí, aprobar"

    }, () => {

        mostrarCarga("Aprobando registros...");
        form.action = boton.getAttribute("formaction");
        form.submit();

    });

}



// ==========================================
// RECHAZAR SELECCIONADOS
// ==========================================
function confirmarRechazarSeleccionados(form, boton) {

    const seleccionados =
        document.querySelectorAll('.checkItem:checked').length;

    if (seleccionados === 0) {

        alertaError("Seleccione al menos un registro.");

        return;

    }

    confirmar({

        titulo: "Rechazar registros",

        mensaje: `
            <p>

                Se rechazarán
                <b>${seleccionados}</b>
                registros.

            </p>

            <p style="color:#dc3545">

                Posteriormente deberá indicar
                el motivo del rechazo.

            </p>
        `,

        icono: "warning",

        confirmar: "Continuar"

    }, () => {
        form.action = boton.getAttribute("formaction");
        form.submit();

    });

}

// ==========================================
// APROBACION LOTE GERENTE COREANO
// ==========================================

function confirmarAprobacionLote(url, boton) {

    confirmar({

        titulo: `Aprobar Archivo #${boton.dataset.lote}`,

        mensaje: `

        <div style="text-align:left">

            <table class="table table-bordered table-sm">

                <tr>
                    <th>📅 Fecha</th>
                    <td>${boton.dataset.fecha}</td>
                </tr>

                <tr>
                    <th>🏢 Departamento</th>
                    <td>${boton.dataset.departamento}</td>
                </tr>

                <tr>
                    <th>👤 Cargado por</th>
                    <td>${boton.dataset.usuario}</td>
                </tr>

                <tr>
                    <th>🇲🇽 Gerente MX</th>
                    <td>${boton.dataset.gerentemx}</td>
                </tr>

                <tr>
                    <th>👥 Empleados</th>
                    <td>${boton.dataset.empleados}</td>
                </tr>

                <tr>
                    <th>⏱ Horas</th>
                    <td>${boton.dataset.horas}</td>
                </tr>

            </table>

            <div class="alert alert-success mt-3">

                Todos los registros serán aprobados y enviados a
                <strong>Recursos Humanos</strong>.

            </div>

        </div>

        `,

        icono: "question",

        confirmar: "Sí, aprobar archivo"

    }, () => {

        mostrarCarga("Aprobando archivo...");

        window.location.href = url;

    });

}
