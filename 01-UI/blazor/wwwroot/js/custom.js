window.changeBodyClassName = (className) => {
    $('body').removeAttr('class');
    $('body').attr('class', className);
}

window.refrehsPage = () => {
    window.location.reload();
}

window.downloadPdf = (dataUrl, filename) => {
    var a = document.createElement("a");
    a.href = dataUrl;
    a.download = filename;
    a.style.display = "none";
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
}