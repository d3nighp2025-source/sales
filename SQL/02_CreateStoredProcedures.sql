-- =============================================
-- Stored Procedures untuk Database Salesdb
-- =============================================

USE Salesdb;
GO

-- SP: Get Stock Position Report
CREATE OR ALTER PROCEDURE sp_GetStockPosition
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_StockPosition ORDER BY NamaBarang;
END;
GO

-- SP: Get Stock Movement Report
CREATE OR ALTER PROCEDURE sp_GetStockMovement
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @BarangId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    SELECT *
    FROM vw_StockMovement
    WHERE Tanggal BETWEEN @StartDate AND @EndDate
        AND (@BarangId IS NULL OR KodeBarang IN (SELECT Kode FROM Barang WHERE Id = @BarangId))
    ORDER BY Tanggal, NoReferensi;
END;
GO

-- SP: Update Stock Barang (recalculate stock)
CREATE OR ALTER PROCEDURE sp_UpdateStockBarang
    @BarangId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TotalJual INT, @TotalBeli INT, @TotalBadStock INT;
    
    SELECT @TotalJual = COALESCE(SUM(pd.Qty), 0)
    FROM PenjualanDetail pd
    WHERE pd.BarangId = @BarangId;
    
    SELECT @TotalBeli = COALESCE(SUM(pmd.Qty), 0)
    FROM PembelianDetail pmd
    WHERE pmd.BarangId = @BarangId;
    
    SELECT @TotalBadStock = COALESCE(SUM(bs.Qty), 0)
    FROM BadStock bs
    WHERE bs.BarangId = @BarangId;
    
    UPDATE Barang
    SET Jual = @TotalJual,
        Beli = @TotalBeli,
        BadStock = @TotalBadStock,
        SaldoAkhir = SaldoAwal + @TotalBeli - @TotalJual - @TotalBadStock,
        UpdatedAt = GETDATE()
    WHERE Id = @BarangId;
END;
GO

-- SP: Get Sales Report
CREATE OR ALTER PROCEDURE sp_GetSalesReport
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @CustomerId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    SELECT 
        p.Id,
        p.NoFaktur,
        p.Tanggal,
        c.Nama AS NamaCustomer,
        p.TotalAmount,
        p.Keterangan,
        COUNT(pd.Id) AS JumlahItem,
        SUM(pd.Qty) AS TotalQty
    FROM Penjualan p
    INNER JOIN Customer c ON p.CustomerId = c.Id
    LEFT JOIN PenjualanDetail pd ON p.Id = pd.PenjualanId
    WHERE p.Tanggal BETWEEN @StartDate AND @EndDate
        AND (@CustomerId IS NULL OR p.CustomerId = @CustomerId)
    GROUP BY p.Id, p.NoFaktur, p.Tanggal, c.Nama, p.TotalAmount, p.Keterangan
    ORDER BY p.Tanggal DESC;
END;
GO

-- SP: Get Purchase Report
CREATE OR ALTER PROCEDURE sp_GetPurchaseReport
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @SupplierId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    SELECT 
        pm.Id,
        pm.NoFaktur,
        pm.Tanggal,
        s.Nama AS NamaSupplier,
        pm.TotalAmount,
        pm.Keterangan,
        COUNT(pmd.Id) AS JumlahItem,
        SUM(pmd.Qty) AS TotalQty
    FROM Pembelian pm
    INNER JOIN Supplier s ON pm.SupplierId = s.Id
    LEFT JOIN PembelianDetail pmd ON pm.Id = pmd.PembelianId
    WHERE pm.Tanggal BETWEEN @StartDate AND @EndDate
        AND (@SupplierId IS NULL OR pm.SupplierId = @SupplierId)
    GROUP BY pm.Id, pm.NoFaktur, pm.Tanggal, s.Nama, pm.TotalAmount, pm.Keterangan
    ORDER BY pm.Tanggal DESC;
END;
GO

-- SP: Get Dead Stock Report
CREATE OR ALTER PROCEDURE sp_GetDeadStock
    @Days INT = 90
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT *
    FROM vw_DeadStock
    WHERE DaysSinceLastTransaction >= @Days
    ORDER BY DaysSinceLastTransaction DESC;
END;
GO

-- SP: Get Fast/Slow Moving Report
CREATE OR ALTER PROCEDURE sp_GetFastSlowMoving
    @Months INT = 3
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @StartDate DATE = DATEADD(MONTH, -@Months, GETDATE());
    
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
    LEFT JOIN Penjualan p ON pd.PenjualanId = p.Id AND p.Tanggal >= @StartDate
    GROUP BY b.Id, b.Kode, b.Nama, k.Nama
    ORDER BY TotalTerjual DESC;
END;
GO

-- SP: Generate Sales Invoice Data
CREATE OR ALTER PROCEDURE sp_GetSalesInvoice
    @PenjualanId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        p.NoFaktur,
        p.Tanggal,
        c.Kode AS KodeCustomer,
        c.Nama AS NamaCustomer,
        c.Alamat AS AlamatCustomer,
        c.Telepon AS TeleponCustomer,
        b.Kode AS KodeBarang,
        b.Nama AS NamaBarang,
        b.Satuan,
        pd.Qty,
        pd.HargaJual,
        pd.Subtotal,
        p.TotalAmount,
        p.Keterangan
    FROM Penjualan p
    INNER JOIN Customer c ON p.CustomerId = c.Id
    INNER JOIN PenjualanDetail pd ON p.Id = pd.PenjualanId
    INNER JOIN Barang b ON pd.BarangId = b.Id
    WHERE p.Id = @PenjualanId
    ORDER BY pd.Id;
END;
GO

-- SP: Generate Purchase Invoice Data
CREATE OR ALTER PROCEDURE sp_GetPurchaseInvoice
    @PembelianId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        pm.NoFaktur,
        pm.Tanggal,
        s.Kode AS KodeSupplier,
        s.Nama AS NamaSupplier,
        s.Alamat AS AlamatSupplier,
        s.Telepon AS TeleponSupplier,
        b.Kode AS KodeBarang,
        b.Nama AS NamaBarang,
        b.Satuan,
        pmd.Qty,
        pmd.HargaBeli,
        pmd.Subtotal,
        pm.TotalAmount,
        pm.Keterangan
    FROM Pembelian pm
    INNER JOIN Supplier s ON pm.SupplierId = s.Id
    INNER JOIN PembelianDetail pmd ON pm.Id = pmd.PembelianId
    INNER JOIN Barang b ON pmd.BarangId = b.Id
    WHERE pm.Id = @PembelianId
    ORDER BY pmd.Id;
END;
GO

-- SP: Recalculate All Stock
CREATE OR ALTER PROCEDURE sp_RecalculateAllStock
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @BarangId INT;
    DECLARE cur CURSOR FOR SELECT Id FROM Barang;
    
    OPEN cur;
    FETCH NEXT FROM cur INTO @BarangId;
    
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXEC sp_UpdateStockBarang @BarangId;
        FETCH NEXT FROM cur INTO @BarangId;
    END;
    
    CLOSE cur;
    DEALLOCATE cur;
    
    PRINT 'All stock recalculated successfully.';
END;
GO
