using System.Net;
using System.Net.NetworkInformation;
using QRCoder;

namespace DBapplication;

internal static class PhoneSharing
{
    static LocalApi? phone;
    static string? link;
    static bool PrivateAddress(IPAddress ip)
    {
        var b = ip.GetAddressBytes();
        return b.Length == 4 && (b[0] == 10 || (b[0] == 192 && b[1] == 168) || (b[0] == 172 && b[1] >= 16 && b[1] <= 31));
    }

    internal static async Task StopSharing()
    {
        var old = phone;
        phone = null;
        link = null;
        if (old != null) await old.DisposeAsync();
    }

    internal static async Task PairPhone(Form owner)
    {
        try
        {
            if (link != null && MessageBox.Show(owner, "Stop sharing? Choose No to show the QR code again.", "Phone connection", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { await StopSharing(); return; }
            if (link == null)
            {
                var ips = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up)
                    .OrderByDescending(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                    .SelectMany(n => n.GetIPProperties().UnicastAddresses).Select(a => a.Address)
                    .Where(PrivateAddress).Distinct().ToArray();
                if (ips.Length == 0) throw new Exception("Connect your PC and phone to the same private Wi-Fi.");
                using var prompt = new Form
                {
                    Text = "Share on private Wi-Fi",
                    ClientSize = new Size(440, 205),
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false
                };
                var choice = new ComboBox { Left = 20, Top = 108, Width = 395, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = ips };
                var start = new Button { Text = "Start sharing", Left = 275, Top = 152, Width = 140, Height = 34, DialogResult = DialogResult.OK };
                prompt.Controls.AddRange(new Control[]{choice,start,new Label{Left=20,Top=15,Width=398,Height=90,
                    Text="For classroom demos only. This link uses unencrypted HTTP. Use a trusted private network and fictional accounts. Anyone with the link on this network can access the sign-in page.\n\nChoose this computer’s Wi-Fi address."}});
                if (prompt.ShowDialog(owner) != DialogResult.OK) return;
                var address = (IPAddress)choice.SelectedItem!;
                var host = phone = new LocalApi();
                link = await Task.Run(() => host.StartAsync(address));
            }
            using var dialog = new Form { Text = "Galab • phone", ClientSize = new Size(460, 465), StartPosition = FormStartPosition.CenterParent };
            using var data = QRCodeGenerator.GenerateQrCode(link, QRCodeGenerator.ECCLevel.M);
            using var qr = new QRCode(data);
            using var image = qr.GetGraphic(7);
            dialog.Controls.Add(new PictureBox { Image = image, SizeMode = PictureBoxSizeMode.Zoom, Left = 80, Top = 46, Width = 300, Height = 300 });
            dialog.Controls.Add(new Label { Text = "Android app: copy the QR link and paste it into Galab.", Top = 16, Left = 30, Width = 400, TextAlign = ContentAlignment.MiddleCenter });
            dialog.Controls.Add(new TextBox { Text = link, ReadOnly = true, Top = 350, Left = 16, Width = 428 });
            dialog.Controls.Add(new Label { Text = "Close this box to continue using Windows. Leave the app running.\nOpen Phones again to stop sharing.", Left = 10, Width = 440, Top = 397, Height = 55, TextAlign = ContentAlignment.TopCenter });
            dialog.ShowDialog(owner);
        }
        catch (Exception e)
        {
            await StopSharing();
            MessageBox.Show(owner, e.Message, "Phone sharing");
        }
    }
}