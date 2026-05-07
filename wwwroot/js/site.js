// SalesApp - Main JavaScript File
var SalesApp = SalesApp || {};

// Autocomplete & Barcode Search Module
SalesApp.Autocomplete = {
    init: function (inputId, resultsId, hiddenIdField, hiddenNameField, onSelect) {
        var $input = $('#' + inputId);
        var $results = $('#' + resultsId);
        $input.on('input', function () {
            var term = $(this).val();
            if (term.length < 2) { $results.hide(); return; }
            $.get('/Barang/Search', { term: term }, function (data) {
                var html = '';
                data.forEach(function (b) {
                    html += '<a href="#" class="list-group-item list-group-item-action autocomplete-item" data-id="'+b.id+'" data-kode="'+b.kode+'" data-nama="'+b.nama+'" data-hargabeli="'+b.hargaBeli+'" data-hargajual="'+b.hargaJual+'" data-stok="'+b.saldoAkhir+'"><strong>'+b.kode+'</strong> - '+b.nama+' (Stok: '+b.saldoAkhir+')</a>';
                });
                if (data.length === 0) html = '<div class="list-group-item text-muted">Tidak ditemukan</div>';
                $results.html(html).show();
            });
        });
        $(document).on('click', '.autocomplete-item', function (e) {
            e.preventDefault();
            var item = { id: $(this).data('id'), kode: $(this).data('kode'), nama: $(this).data('nama'), hargaBeli: $(this).data('hargabeli'), hargaJual: $(this).data('hargajual'), stok: $(this).data('stok') };
            $('#' + hiddenIdField).val(item.id);
            if (hiddenNameField) $('#' + hiddenNameField).val(item.nama);
            $input.val(item.kode + ' - ' + item.nama);
            $results.hide();
            if (typeof onSelect === 'function') onSelect(item);
        });
        $input.on('keydown', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                var val = $(this).val().trim();
                if (val) {
                    $.get('/Barang/GetByBarcode', { barcode: val }, function (data) {
                        var item = { id: data.id, kode: data.kode, nama: data.nama, hargaBeli: data.hargaBeli, hargaJual: data.hargaJual, stok: data.saldoAkhir };
                        $('#' + hiddenIdField).val(item.id);
                        if (hiddenNameField) $('#' + hiddenNameField).val(item.nama);
                        $input.val(item.kode + ' - ' + item.nama);
                        if (typeof onSelect === 'function') onSelect(item);
                    }).fail(function () { alert('Barang dengan barcode tersebut tidak ditemukan!'); });
                }
            }
        });
        $(document).click(function (e) { if (!$(e.target).closest('#' + inputId + ', #' + resultsId).length) $results.hide(); });
    }
};

// Chart Module
SalesApp.Charts = {
    salesChart: null, purchaseChart: null,
    initDashboardCharts: function () { this.loadSalesChart(); this.loadPurchaseChart(); },
    loadSalesChart: function () {
        var self = this;
        $.get('/Report/GetSalesChartData', function (data) {
            var ctx = document.getElementById('salesChart');
            if (!ctx) return;
            if (self.salesChart) self.salesChart.destroy();
            self.salesChart = new Chart(ctx.getContext('2d'), {
                type: 'bar',
                data: { labels: data.labels, datasets: [{ label: 'Penjualan (Rp)', data: data.values, backgroundColor: 'rgba(94,114,228,0.7)', borderColor: 'rgba(94,114,228,1)', borderWidth: 1, borderRadius: 4 }] },
                options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: true, position: 'top' }, tooltip: { callbacks: { label: function (c) { return 'Rp ' + c.raw.toLocaleString('id-ID'); } } } }, scales: { y: { beginAtZero: true, ticks: { callback: function (v) { return 'Rp ' + v.toLocaleString('id-ID'); } } } } }
            });
        });
    },
    loadPurchaseChart: function () {
        var self = this;
        $.get('/Report/GetPurchaseChartData', function (data) {
            var ctx = document.getElementById('purchaseChart');
            if (!ctx) return;
            if (self.purchaseChart) self.purchaseChart.destroy();
            self.purchaseChart = new Chart(ctx.getContext('2d'), {
                type: 'line',
                data: { labels: data.labels, datasets: [{ label: 'Pembelian (Rp)', data: data.values, backgroundColor: 'rgba(45,206,137,0.2)', borderColor: 'rgba(45,206,137,1)', borderWidth: 2, fill: true, tension: 0.3, pointRadius: 4, pointBackgroundColor: 'rgba(45,206,137,1)' }] },
                options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: true, position: 'top' }, tooltip: { callbacks: { label: function (c) { return 'Rp ' + c.raw.toLocaleString('id-ID'); } } } }, scales: { y: { beginAtZero: true, ticks: { callback: function (v) { return 'Rp ' + v.toLocaleString('id-ID'); } } } } }
            });
        });
    }
};

// Utility Functions
SalesApp.Utils = {
    formatCurrency: function (val) { return 'Rp ' + Number(val).toLocaleString('id-ID'); },
    formatDate: function (dateStr) { return new Date(dateStr).toLocaleDateString('id-ID'); },
    confirmDelete: function (msg) { return confirm(msg || 'Apakah Anda yakin ingin menghapus data ini?'); }
};

// DataTable & Chart Init
$(document).ready(function () {
    if ($.fn.DataTable) {
        $('.data-table').each(function () {
            if (!$.fn.DataTable.isDataTable(this)) {
                $(this).DataTable({
                    language: { search: "Cari:", lengthMenu: "Tampilkan _MENU_ data", info: "Menampilkan _START_ - _END_ dari _TOTAL_ data", infoEmpty: "Tidak ada data", emptyTable: "Tidak ada data tersedia", paginate: { first: "Pertama", last: "Terakhir", next: "&#8250;", previous: "&#8249;" } },
                    pageLength: 10, responsive: true, order: []
                });
            }
        });
    }
    if ($('#salesChart').length || $('#purchaseChart').length) { SalesApp.Charts.initDashboardCharts(); }
});
