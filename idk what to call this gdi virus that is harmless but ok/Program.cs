using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading;
using System.IO;

namespace ReknownVenomGDI
{
    static class Program
    {
        // --- REAL BSOD INTERNALS ---
        [DllImport("ntdll.dll")] public static extern uint RtlAdjustPrivilege(int p, bool e, bool t, out bool v);
        [DllImport("ntdll.dll")] public static extern uint NtRaiseHardError(uint s, uint n, uint u, IntPtr p, uint o, out uint r);

        // --- GDI CAPABILITIES ---
        [DllImport("user32.dll")] static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll")] static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] static extern bool BitBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int sx, int sy, uint r);
        [DllImport("gdi32.dll")] static extern bool StretchBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int sx, int sy, int sw, int sh, uint r);

        static Random rnd = new Random();
        static int sw = Screen.PrimaryScreen.Bounds.Width;
        static int sh = Screen.PrimaryScreen.Bounds.Height;
        static string avatarPath = @"C:\Users\DMARA\Downloads\avatarimage.png";

        [STAThread]
        static void Main()
        {
            // CREATE CREDITS FILE
            string credits = "--- GDI CHAOS CREDITS ---\n" +
                             "Creator: ReknownVenom (YouTube)\n" +
                             "Cameos & Shoutouts:\n" +
                             "- Cyber Soldier (Clut / ClutterTech)\n" +
                             "- Crypto NWO\n" +
                             "- MEMZ Creator (Leurak)\n" +
                             "Note: This is a harmless GDI simulation ending in a real BSOD.";
            File.WriteAllText("Credits.txt", credits);

            // SHORT WARNING
            string warn = "WARNING: Intense GDI effects & real BSOD in 3 mins. " +
                          "Check Credits.txt for cameos (Cyber Soldier, etc). " +
                          "Run this? (Made by ReknownVenom)";

            if (MessageBox.Show(warn, "ReknownVenom GDI", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            // START PAYLOADS
            new Thread(PlayHardstyle).Start();
            new Thread(MandelaWindows).Start();

            DateTime endTime = DateTime.Now.AddMinutes(3);
            Image avatar = File.Exists(avatarPath) ? Image.FromFile(avatarPath) : null;
            List<Point> trail = new List<Point>();

            while (DateTime.Now < endTime)
            {
                IntPtr hdc = GetWindowDC(GetDesktopWindow());
                using (Graphics g = Graphics.FromHdc(hdc))
                {
                    // CENTERED ICON TRAIL (Fixed 16px offset)
                    Point m = Cursor.Position;
                    trail.Add(m);
                    if (trail.Count > 15) trail.RemoveAt(0);
                    foreach (Point p in trail) g.DrawIcon(SystemIcons.Hand, p.X - 16, p.Y - 16);

                    // AVATAR & FUCKED TEXT
                    if (avatar != null && rnd.Next(10) > 7) g.DrawImage(avatar, rnd.Next(sw), rnd.Next(sh), 160, 160);
                    if (rnd.Next(20) > 18)
                    {
                        using (Font f = new Font("Fredoka", rnd.Next(40, 80), FontStyle.Bold))
                            g.DrawString("your computer has been \"fucked\"", f, Brushes.Red, rnd.Next(sw / 2), rnd.Next(sh / 2));
                    }

                    // MEMZ TUNNEL/JIGGLE
                    if (rnd.Next(100) > 94)
                        StretchBlt(hdc, 20, 20, sw - 40, sh - 40, hdc, 0, 0, sw, sh, 0x00CC0020);
                }
                ReleaseDC(GetDesktopWindow(), hdc);
                Thread.Sleep(10);
            }

            // TRIGGER THE REAL BSOD
            bool v; RtlAdjustPrivilege(19, true, false, out v);
            uint r; NtRaiseHardError(0xC0000022, 0, 0, IntPtr.Zero, 6, out r);
        }

        static void MandelaWindows()
        {
            while (true)
            {
                Form f = new Form
                {
                    Size = new Size(300, 120),
                    Text = "RISK",
                    TopMost = true,
                    FormBorderStyle = FormBorderStyle.FixedToolWindow,
                    StartPosition = FormStartPosition.Manual,
                    Location = new Point(rnd.Next(sw - 300), rnd.Next(sh - 120))
                };
                Label l = new Label { Text = "NOTHING IS WORTH THE RISK", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 10, FontStyle.Bold) };
                f.Controls.Add(l);
                f.Show();
                Thread.Sleep(100); // 0.1s Cooldown
                f.Close();
            }
        }

        static void PlayHardstyle()
        {
            uint t = 0;
            while (true)
            {
                uint freq = (uint)((t * (t >> 8 | t >> 9) & 46 & t >> 8) ^ (t & t >> 13 | t >> 6)) % 900 + 200;
                Console.Beep((int)freq, 50);
                t++;
            }
        }
    }
}
