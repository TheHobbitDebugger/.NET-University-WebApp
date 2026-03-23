// Inizializza il QR code solo quando il DOM è completamente carico.
window.addEventListener("load", () => {
    // Legge l'URL da codificare dall'attributo data-url del nodo dedicato.
    const uri = document.getElementById("qrCodeData").getAttribute("data-url");

    // Genera il QR code dentro il contenitore #qrCode usando la libreria qrcodejs.
    new QRCode(document.getElementById("qrCode"), {
        text: uri,
        width: 150,
        height: 150
    });
});
