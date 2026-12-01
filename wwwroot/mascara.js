// Aplica a máscara (00) 00000-0000 enquanto o usuário digita o telefone.
// O evento é tratado no documento, então funciona mesmo depois que o Blazor redesenha a tela.
document.addEventListener("input", function (evento) {
    const campo = evento.target;
    if (!(campo instanceof HTMLInputElement) || campo.dataset.mascara !== "telefone") {
        return;
    }

    const numeros = campo.value.replace(/\D/g, "").slice(0, 11);
    let formatado = numeros;

    if (numeros.length > 0) {
        formatado = "(" + numeros.slice(0, 2);
    }
    if (numeros.length > 2) {
        formatado += ") " + numeros.slice(2, numeros.length > 10 ? 7 : 6);
    }
    if (numeros.length > 6) {
        formatado += "-" + numeros.slice(numeros.length > 10 ? 7 : 6);
    }

    campo.value = formatado;
});
