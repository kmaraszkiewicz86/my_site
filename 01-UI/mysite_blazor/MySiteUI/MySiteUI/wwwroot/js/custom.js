window.changeBodyClassName = (className) => {
    $('body').removeAttr('class');
    $('body').attr('class', className);
}

window.refrehsPage = () => {
    window.location.reload();
}

window.downloadPdf = (pdfPath) => {
    var link = document.createElement('a');
    link.href = pdfPath;
    link.download = pdfPath.split("/").pop();
    link.dispatchEvent(new MouseEvent('click'));
}