Imports System.Windows.Forms

Friend Module Program

    <STAThread()>
    Friend Sub Main(args As String())
        ' DpiUnaware: Windows yang menskalakan seluruh jendela, sehingga tata letak sama persis
        ' dengan desain 100% di layar 125% atau 150%. Efek samping: teks sedikit kurang tajam.
        ' Kalau semua halaman sudah terlihat rapi dan ingin teks lebih tajam, coba ganti ke
        ' HighDpiMode.SystemAware, lalu periksa lagi semua halaman. Kalau ada yang berantakan, kembalikan ke DpiUnaware.
        Application.SetHighDpiMode(HighDpiMode.DpiUnaware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm())
    End Sub

End Module
