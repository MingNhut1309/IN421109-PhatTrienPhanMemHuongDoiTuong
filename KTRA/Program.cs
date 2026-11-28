using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace KTRA;

public enum TrangThaiXe { SanSang, DangChoThue, DangBaoTri }

[Flags]
public enum LoaiGplx { KhongCo = 0, MoTo = 1, OTo = 2 }

public enum LoiThue { PhuongTienKhongSanSang, KhongDuGplx, ThoiGianKhongHopLe }

public class ThueXeException : Exception
{
    public LoiThue Loi { get; }
    public ThueXeException(LoiThue loi, string message) : base(message) => Loi = loi;
}

public interface IGiamGia
{
    decimal TyLeGiam { get; }
}

public static class TienIch
{
    public static long SoGioLamTronLen(TimeSpan ts)
        => ts <= TimeSpan.Zero ? 0 : (ts.Ticks + TimeSpan.TicksPerHour - 1) / TimeSpan.TicksPerHour;

    public static long SoNgayThue(DateTime nhan, DateTime hen)
    {
        long ticks = (hen - nhan).Ticks;
        long ngay = (ticks + TimeSpan.TicksPerDay - 1) / TimeSpan.TicksPerDay;
        return Math.Max(1, ngay);
    }

    public static string DinhDangTien(decimal tien)
        => tien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
}

public abstract class PhuongTien
{
    private string _maXe = "";
    private string _hang = "";
    private int _namSanXuat;

    protected PhuongTien(string maXe, string hang, int namSanXuat)
    {
        MaXe = maXe;
        Hang = hang;
        NamSanXuat = namSanXuat;
        TrangThai = TrangThaiXe.SanSang;
    }

    public string MaXe
    {
        get => _maXe;
        set => _maXe = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Mã xe không được rỗng.") : value.Trim();
    }

    public string Hang
    {
        get => _hang;
        set => _hang = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Hãng sản xuất không được rỗng.") : value.Trim();
    }

    public int NamSanXuat
    {
        get => _namSanXuat;
        set => _namSanXuat = (value < 1990 || value > DateTime.Now.Year + 1)
            ? throw new ArgumentException("Năm sản xuất không hợp lệ.") : value;
    }

    public TrangThaiXe TrangThai { get; set; }

    public abstract LoaiGplx GplxYeuCau { get; }

    public abstract decimal TinhTienThue(DateTime nhan, DateTime hen, DateTime tra, double soKm);
}

public class XeDap : PhuongTien
{
    private const decimal GiaMoiGio = 15_000m;
    private const decimal TranMoi24Gio = 100_000m;

    public XeDap(string maXe, string hang, int nam) : base(maXe, hang, nam) { }

    public override LoaiGplx GplxYeuCau => LoaiGplx.KhongCo;

    public override decimal TinhTienThue(DateTime nhan, DateTime hen, DateTime tra, double soKm)
    {
        long gio = TienIch.SoGioLamTronLen(tra - nhan);
        long soChu24 = gio / 24;
        long gioLe = gio % 24;
        return soChu24 * TranMoi24Gio + Math.Min(gioLe * GiaMoiGio, TranMoi24Gio);
    }
}

public abstract class PhuongTienCoBienSo : PhuongTien
{
    private string _bienSo = "";

    protected PhuongTienCoBienSo(string maXe, string hang, int nam, string bienSo)
        : base(maXe, hang, nam) => BienSo = bienSo;

    public string BienSo
    {
        get => _bienSo;
        set => _bienSo = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Biển số không được rỗng.") : value.Trim();
    }
}

public class XeMay : PhuongTienCoBienSo
{
    private const decimal GiaNgay = 150_000m;
    private const decimal PhiTreMoiGio = 30_000m;

    public XeMay(string maXe, string hang, int nam, string bienSo)
        : base(maXe, hang, nam, bienSo) { }

    public override LoaiGplx GplxYeuCau => LoaiGplx.MoTo;

    public override decimal TinhTienThue(DateTime nhan, DateTime hen, DateTime tra, double soKm)
    {
        long ngay = TienIch.SoNgayThue(nhan, hen);
        long gioTre = TienIch.SoGioLamTronLen(tra - hen);
        return ngay * GiaNgay + gioTre * PhiTreMoiGio;
    }
}

public class OToDien : PhuongTienCoBienSo
{
    private const decimal GiaNgay = 800_000m;
    private const double KmToiDaMoiNgay = 200;
    private const decimal GiaKmVuot = 2_000m;

    public OToDien(string maXe, string hang, int nam, string bienSo)
        : base(maXe, hang, nam, bienSo) { }

    public override LoaiGplx GplxYeuCau => LoaiGplx.OTo;

    public override decimal TinhTienThue(DateTime nhan, DateTime hen, DateTime tra, double soKm)
    {
        if (soKm < 0) throw new ArgumentException("Số km không hợp lệ.");
        long ngay = TienIch.SoNgayThue(nhan, hen);
        double kmVuot = Math.Max(0, soKm - KmToiDaMoiNgay * ngay);
        return ngay * GiaNgay + (decimal)kmVuot * GiaKmVuot;
    }
}

public abstract class KhachHang : IGiamGia
{
    private string _ma = "";
    private string _hoTen = "";
    private string _soDienThoai = "";

    protected KhachHang(string ma, string hoTen, string soDienThoai, LoaiGplx gplx)
    {
        Ma = ma;
        HoTen = hoTen;
        SoDienThoai = soDienThoai;
        Gplx = gplx;
    }

    public string Ma
    {
        get => _ma;
        set => _ma = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Mã khách hàng không được rỗng.") : value.Trim();
    }

    public string HoTen
    {
        get => _hoTen;
        set => _hoTen = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Họ tên không được rỗng.") : value.Trim();
    }

    public string SoDienThoai
    {
        get => _soDienThoai;
        set => _soDienThoai = (value != null && Regex.IsMatch(value, @"^\d{10}$"))
            ? value : throw new ArgumentException("Số điện thoại phải gồm đúng 10 chữ số.");
    }

    public LoaiGplx Gplx { get; set; }

    public abstract decimal TyLeGiam { get; }

    public bool CoGplx(LoaiGplx yeuCau) => (Gplx & yeuCau) == yeuCau;

    public decimal TinhTienSauGiam(decimal tongTien) => tongTien - tongTien * TyLeGiam;
}

public class KhachVangLai : KhachHang
{
    public KhachVangLai(string ma, string hoTen, string sdt, LoaiGplx gplx)
        : base(ma, hoTen, sdt, gplx) { }
    public override decimal TyLeGiam => 0m;
}

public class KhachHangBac : KhachHang
{
    public KhachHangBac(string ma, string hoTen, string sdt, LoaiGplx gplx)
        : base(ma, hoTen, sdt, gplx) { }
    public override decimal TyLeGiam => 0.05m;
}

public class KhachHangVang : KhachHang
{
    public KhachHangVang(string ma, string hoTen, string sdt, LoaiGplx gplx)
        : base(ma, hoTen, sdt, gplx) { }
    public override decimal TyLeGiam => 0.10m;
}

public class PhieuThue
{
    public string MaPhieu { get; }
    public KhachHang KhachHang { get; }
    public PhuongTien PhuongTien { get; }
    public DateTime ThoiDiemNhan { get; }
    public DateTime ThoiDiemHenTra { get; }
    public bool DaTra { get; private set; }

    public PhieuThue(string maPhieu, KhachHang khach, PhuongTien xe, DateTime nhan, DateTime henTra)
    {
        if (string.IsNullOrWhiteSpace(maPhieu))
            throw new ArgumentException("Mã phiếu không được rỗng.");
        if (henTra <= nhan)
            throw new ThueXeException(LoiThue.ThoiGianKhongHopLe,
                "Thời điểm hẹn trả phải sau thời điểm nhận xe.");
        if (xe.TrangThai != TrangThaiXe.SanSang)
            throw new ThueXeException(LoiThue.PhuongTienKhongSanSang,
                $"Phương tiện {xe.MaXe} không ở trạng thái Sẵn sàng (hiện: {xe.TrangThai}).");
        if (!khach.CoGplx(xe.GplxYeuCau))
            throw new ThueXeException(LoiThue.KhongDuGplx,
                $"Khách {khach.HoTen} không có GPLX phù hợp để thuê xe {xe.MaXe}.");

        MaPhieu = maPhieu;
        KhachHang = khach;
        PhuongTien = xe;
        ThoiDiemNhan = nhan;
        ThoiDiemHenTra = henTra;
        xe.TrangThai = TrangThaiXe.DangChoThue;
    }

    public decimal TraXe(DateTime thoiDiemTra, double soKm = 0, bool biHuHong = false)
    {
        if (DaTra) throw new InvalidOperationException("Phiếu thuê này đã được trả xe.");
        if (thoiDiemTra <= ThoiDiemNhan)
            throw new ThueXeException(LoiThue.ThoiGianKhongHopLe,
                "Thời điểm trả phải sau thời điểm nhận.");

        decimal tong = PhuongTien.TinhTienThue(ThoiDiemNhan, ThoiDiemHenTra, thoiDiemTra, soKm);
        decimal phaiTra = KhachHang.TinhTienSauGiam(tong);

        PhuongTien.TrangThai = biHuHong ? TrangThaiXe.DangBaoTri : TrangThaiXe.SanSang;
        DaTra = true;
        return phaiTra;
    }
}

public static class Program
{
    private static int _soDat = 0, _tong = 0;

    private static void ChayTest(string ma, string moTa, string kyVong, Func<string> hanhDong)
    {
        string thucTe;
        try { thucTe = hanhDong(); }
        catch (ThueXeException ex)
        {
            thucTe = ex.Loi switch
            {
                LoiThue.KhongDuGplx => "Từ chối, báo lỗi GPLX",
                LoiThue.PhuongTienKhongSanSang => "Từ chối, báo lỗi trạng thái",
                _ => "Từ chối, báo lỗi thời gian"
            };
            thucTe += $"  [{ex.Message}]";
        }

        bool dat = thucTe.StartsWith(kyVong);
        _tong++;
        if (dat) _soDat++;

        Console.WriteLine($"{ma}: {moTa}");
        Console.WriteLine($"   Thực tế   : {thucTe}");
        Console.WriteLine($"   Mong đợi  : {kyVong}");
        Console.WriteLine($"   Kết quả   : {(dat ? "ĐẠT" : "KHÔNG ĐẠT")}");
        Console.WriteLine();
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var t0 = new DateTime(2026, 10, 1, 8, 0, 0);

        var khachVL = new KhachVangLai("KH01", "Nguyễn Văn An", "0901234567", LoaiGplx.MoTo | LoaiGplx.OTo);
        var khachVang = new KhachHangVang("KH02", "Trần Thị Bình", "0912345678", LoaiGplx.MoTo);
        var khachBac = new KhachHangBac("KH03", "Lê Văn Cường", "0923456789", LoaiGplx.OTo);
        var khachChiMoTo = new KhachVangLai("KH04", "Phạm Văn Dũng", "0934567890", LoaiGplx.MoTo);

        var xeDap = new XeDap("XD01", "Giant", 2023);
        var xeMay = new XeMay("XM01", "Honda", 2022, "66B1-123.45");
        var oTo = new OToDien("OT01", "VinFast", 2024, "66A-678.90");
        var oToBaoTri = new OToDien("OT02", "VinFast", 2024, "66A-111.22") { TrangThai = TrangThaiXe.DangBaoTri };

        Func<decimal, string> tien = TienIch.DinhDangTien;

        ChayTest("TC01", "Vãng lai thuê xe đạp 3 giờ", "45.000 đ", () =>
            tien(new PhieuThue("P01", khachVL, xeDap, t0, t0.AddHours(3))
                .TraXe(t0.AddHours(3))));

        ChayTest("TC02", "Vãng lai thuê xe đạp 27 giờ", "145.000 đ", () =>
            tien(new PhieuThue("P02", khachVL, xeDap, t0, t0.AddHours(27))
                .TraXe(t0.AddHours(27))));

        ChayTest("TC03", "Vãng lai thuê xe máy 2 ngày, trả trễ 2 giờ 10 phút", "390.000 đ", () =>
            tien(new PhieuThue("P03", khachVL, xeMay, t0, t0.AddDays(2))
                .TraXe(t0.AddDays(2).AddHours(2).AddMinutes(10))));

        ChayTest("TC04", "Vãng lai thuê ô tô điện 1 ngày, đi 350 km", "1.100.000 đ", () =>
            tien(new PhieuThue("P04", khachVL, oTo, t0, t0.AddDays(1))
                .TraXe(t0.AddDays(1), 350)));

        ChayTest("TC05", "Như TC03, khách hạng Vàng", "351.000 đ", () =>
            tien(new PhieuThue("P05", khachVang, xeMay, t0, t0.AddDays(2))
                .TraXe(t0.AddDays(2).AddHours(2).AddMinutes(10))));

        ChayTest("TC06", "Hạng Bạc thuê ô tô điện 2 ngày, đi 380 km", "1.520.000 đ", () =>
            tien(new PhieuThue("P06", khachBac, oTo, t0, t0.AddDays(2))
                .TraXe(t0.AddDays(2), 380)));

        ChayTest("TC07", "Khách chỉ có GPLX mô tô thuê ô tô điện", "Từ chối, báo lỗi GPLX", () =>
        {
            var p = new PhieuThue("P07", khachChiMoTo, oTo, t0, t0.AddDays(1));
            return "Lập phiếu thành công " + p.MaPhieu;
        });

        ChayTest("TC08", "Thuê phương tiện đang Đang bảo trì", "Từ chối, báo lỗi trạng thái", () =>
        {
            var p = new PhieuThue("P08", khachVL, oToBaoTri, t0, t0.AddDays(1));
            return "Lập phiếu thành công " + p.MaPhieu;
        });

        Console.WriteLine($"Tổng kết: {_soDat}/{_tong} kịch bản ĐẠT.");
    }
}