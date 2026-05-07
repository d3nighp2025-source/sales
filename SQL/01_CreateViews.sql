-- =============================================
-- SQL Views untuk Database Salesdb
-- =============================================

USE Salesdb;
GO

-- View: Kartu Posisi Stock
CREATE OR ALTER VIEW vw_StockPosition
AS
SELECT 
    b.Id AS BarangId,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    b.Satuan,
    b.SaldoAwal,
    b.Beli,
    b.Jual,
    b.BadStock,
    b.SaldoAkhir,
    b.HargaBeli,
    b.HargaJual,
    (b.SaldoAkhir * b.HargaBeli) AS NilaiBeli,
    (b.SaldoAkhir * b.HargaJual) AS NilaiJual,
    k.Nama AS NamaKategori
FROM Barang b
LEFT JOIN Kategori k ON b.KategoriId = k.Id;
GO

-- View: Stock Movement (Barang Masuk & Keluar)
CREATE OR ALTER VIEW vw_StockMovement
AS
SELECT 
    p.Tanggal,
    p.NoFaktur AS NoReferensi,
    'Penjualan' AS TipeTransaksi,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    0 AS QtyMasuk,
    pd.Qty AS QtyKeluar,
    pd.Subtotal AS Nilai
FROM PenjualanDetail pd
INNER JOIN Penjualan p ON pd.PenjualanId = p.Id
INNER JOIN Barang b ON pd.BarangId = b.Id
UNION ALL
SELECT 
    pm.Tanggal,
    pm.NoFaktur AS NoReferensi,
    'Pembelian' AS TipeTransaksi,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    pmd.Qty AS QtyMasuk,
    0 AS QtyKeluar,
    pmd.Subtotal AS Nilai
FROM PembelianDetail pmd
INNER JOIN Pembelian pm ON pmd.PembelianId = pm.Id
INNER JOIN Barang b ON pmd.BarangId = b.Id
UNION ALL
SELECT 
    bs.Tanggal,
    bs.NoBukti AS NoReferensi,
    'Bad Stock' AS TipeTransaksi,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    0 AS QtyMasuk,
    bs.Qty AS QtyKeluar,
    0 AS Nilai
FROM BadStock bs
INNER JOIN Barang b ON bs.BarangId = b.Id;
GO

-- View: Dead Stock
CREATE OR ALTER VIEW vw_DeadStock
AS
SELECT 
    b.Id AS BarangId,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    b.SaldoAkhir,
    (SELECT MAX(p.Tanggal) 
     FROM PenjualanDetail pd 
     INNER JOIN Penjualan p ON pd.PenjualanId = p.Id 
     WHERE pd.BarangId = b.Id) AS LastSaleDate,
    (SELECT MAX(pm.Tanggal) 
     FROM PembelianDetail pmd 
     INNER JOIN Pembelian pm ON pmd.PembelianId = pm.Id 
     WHERE pmd.BarangId = b.Id) AS LastPurchaseDate,
    DATEDIFF(DAY, 
        COALESCE(
            (SELECT MAX(x.Tgl) FROM (
                SELECT MAX(p.Tanggal) AS Tgl FROM PenjualanDetail pd INNER JOIN Penjualan p ON pd.PenjualanId = p.Id WHERE pd.BarangId = b.Id
                UNION ALL
                SELECT MAX(pm.Tanggal) AS Tgl FROM PembelianDetail pmd INNER JOIN Pembelian pm ON pmd.PembelianId = pm.Id WHERE pmd.BarangId = b.Id
            ) x),
            b.CreatedAt
        ),
        GETDATE()
    ) AS DaysSinceLastTransaction
FROM Barang b;
GO

-- View: Fast/Slow Moving Items
CREATE OR ALTER VIEW vw_FastSlowMoving
AS
SELECT 
    b.Id AS BarangId,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    COALESCE(k.Nama, '-') AS Kategori,
    COALESCE(SUM(pd.Qty), 0) AS TotalTerjual,
    COUNT(DISTINCT pd.PenjualanId) AS TotalTransaksi,
    CASE 
        WHEN COALESCE(SUM(pd.Qty), 0) > 50 THEN 'Fast Moving'
        WHEN COALESCE(SUM(pd.Qty), 0) > 10 THEN 'Medium Moving'
        ELSE 'Slow Moving'
    END AS Status
FROM Barang b
LEFT JOIN Kategori k ON b.KategoriId = k.Id
LEFT JOIN PenjualanDetail pd ON b.Id = pd.BarangId
LEFT JOIN Penjualan p ON pd.PenjualanId = p.Id AND p.Tanggal >= DATEADD(MONTH, -3, GETDATE())
GROUP BY b.Id, b.Kode, b.Nama, k.Nama;
GO

-- View: Ringkasan Penjualan per Bulan
CREATE OR ALTER VIEW vw_SalesSummaryMonthly
AS
SELECT 
    YEAR(Tanggal) AS Tahun,
    MONTH(Tanggal) AS Bulan,
    FORMAT(Tanggal, 'yyyy-MM') AS Periode,
    COUNT(*) AS JumlahTransaksi,
    SUM(TotalAmount) AS TotalPenjualan
FROM Penjualan
GROUP BY YEAR(Tanggal), MONTH(Tanggal), FORMAT(Tanggal, 'yyyy-MM');
GO

-- View: Ringkasan Pembelian per Bulan
CREATE OR ALTER VIEW vw_PurchaseSummaryMonthly
AS
SELECT 
    YEAR(Tanggal) AS Tahun,
    MONTH(Tanggal) AS Bulan,
    FORMAT(Tanggal, 'yyyy-MM') AS Periode,
    COUNT(*) AS JumlahTransaksi,
    SUM(TotalAmount) AS TotalPembelian
FROM Pembelian
GROUP BY YEAR(Tanggal), MONTH(Tanggal), FORMAT(Tanggal, 'yyyy-MM');
GO

-- View: Stock Opname Report
CREATE OR ALTER VIEW vw_StockOpnameReport
AS
SELECT 
    so.NoBukti,
    so.Tanggal,
    b.Kode AS KodeBarang,
    b.Nama AS NamaBarang,
    so.StokSistem,
    so.StokFisik,
    so.Selisih,
    so.Keterangan
FROM StockOpname so
INNER JOIN Barang b ON so.BarangId = b.Id;
GO
