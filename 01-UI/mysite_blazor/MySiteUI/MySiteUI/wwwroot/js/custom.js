window.changeBodyClassName = (className) => {
    $('body').removeAttr('class');
    $('body').attr('class', className);
}

window.refrehsPage = () => {
    window.location.reload();
}