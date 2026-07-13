$(document).ready(function () {
    initBookTable();
});

function initBookTable() {
    $('#BookTable').DataTable({
        responsive: true,
        autoWidth: false,
        destroy: true
    });
}

function reloadBookList() {
    return $.ajax({
        url: window.location.pathname,
        type: 'GET'
    }).done(function (html) {
        const $oldTable = $('#BookTable');
        const table = $oldTable.DataTable();

        if ($.fn.DataTable.isDataTable('#BookTable')) {
            table.destroy();
        }

        const $newTable = $(html).find('#BookTable');
        $oldTable.replaceWith($newTable);

        initBookTable();
    });
}