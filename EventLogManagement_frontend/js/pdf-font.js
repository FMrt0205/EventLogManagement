var PDF_FONT_NAME = 'Roboto';
var pdfFontCache = null;

function arrayBufferToBase64(buffer) {
    var bytes = new Uint8Array(buffer);
    var binary = '';
    var chunkSize = 0x8000;
    for (var i = 0; i < bytes.length; i += chunkSize) {
        binary += String.fromCharCode.apply(null, bytes.subarray(i, i + chunkSize));
    }
    return btoa(binary);
}

async function loadPdfFonts() {
    if (pdfFontCache) {
        return pdfFontCache;
    }

    var files = {
        normal: '../assets/fonts/roboto/Roboto-Regular.ttf',
        bold: '../assets/fonts/roboto/Roboto-Bold.ttf'
    };
    var loaded = {};

    for (var style in files) {
        var response = await fetch(files[style]);
        if (!response.ok) {
            throw new Error('Betűtípus betöltési hiba: ' + files[style] + ' (' + response.status + ')');
        }
        loaded[style] = arrayBufferToBase64(await response.arrayBuffer());
    }

    pdfFontCache = loaded;
    return loaded;
}

async function registerPdfFonts(doc) {
    try {
        var fonts = await loadPdfFonts();
        doc.addFileToVFS('Roboto-Regular.ttf', fonts.normal);
        doc.addFont('Roboto-Regular.ttf', PDF_FONT_NAME, 'normal');
        doc.addFileToVFS('Roboto-Bold.ttf', fonts.bold);
        doc.addFont('Roboto-Bold.ttf', PDF_FONT_NAME, 'bold');
        doc.setFont(PDF_FONT_NAME, 'normal');
        return PDF_FONT_NAME;
    } catch (error) {
        console.warn('A PDF betűtípus nem tölthető be, az alapértelmezett lesz használva:', error);
        return 'helvetica';
    }
}
