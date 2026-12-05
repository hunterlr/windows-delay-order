using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.InteropServices;

namespace WindowsDelayOrder
{
    class AdvancedMouseSimulator
    {
            [DllImport("user32.dll", SetLastError = true)]
            static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

            [DllImport("user32.dll")]
            static extern bool SetForegroundWindow(IntPtr hWnd);

            [DllImport("user32.dll")]
            static extern IntPtr WindowFromPoint(POINT point);

            [StructLayout(LayoutKind.Sequential)]
            struct INPUT
            {
                public uint type;
                public InputUnion u;
            }

            [StructLayout(LayoutKind.Explicit)]
            struct InputUnion
            {
                [FieldOffset(0)] public MOUSEINPUT mi;
            }

            [StructLayout(LayoutKind.Sequential)]
            struct MOUSEINPUT
            {
                public int dx;
                public int dy;
                public uint mouseData;
                public uint dwFlags;
                public uint time;
                public IntPtr dwExtraInfo;
            }

            [StructLayout(LayoutKind.Sequential)]
            struct POINT
            {
                public int X;
                public int Y;
            }

            const uint INPUT_MOUSE = 0;
            const uint MOUSEEVENTF_MOVE = 0x0001;
            const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
            const uint MOUSEEVENTF_LEFTUP = 0x0004;
            const uint MOUSEEVENTF_ABSOLUTE = 0x8000;

            static Random rand = new Random();

            public static void SimulateClick(int x, int y)
            {
                // 获取目标窗口句柄
                POINT pt = new POINT { X = x, Y = y };
                IntPtr targetWindow = WindowFromPoint(pt);

                // 激活目标窗口
                //SetForegroundWindow(targetWindow);
                //Thread.Sleep(100);

                // 驱动级移动
                MoveMouse(x, y);

                // 带随机延迟的点击
                ClickWithDelay();
            }

            static void MoveMouse(int x, int y)
            {
                INPUT[] inputs = new INPUT[1];
                inputs[0].type = INPUT_MOUSE;
                inputs[0].u.mi.dx = (int)(x * 65535 / Screen.PrimaryScreen.Bounds.Width);
                inputs[0].u.mi.dy = (int)(y * 65535 / Screen.PrimaryScreen.Bounds.Height);
                inputs[0].u.mi.dwFlags = MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE;
                SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));

                // 添加拟人化抖动
                for (int i = 0; i < 3; i++)
                {
                    inputs[0].u.mi.dx += rand.Next(-2, 3);
                    inputs[0].u.mi.dy += rand.Next(-2, 3);
                    SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
                    Thread.Sleep(10);
                }
            }

            static void ClickWithDelay()
            {
                INPUT[] inputs = new INPUT[2];

                // 按下事件
                inputs[0].type = INPUT_MOUSE;
                inputs[0].u.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;
                SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));

                Thread.Sleep(rand.Next(80, 150));

                // 抬起事件
                inputs[1].type = INPUT_MOUSE;
                inputs[1].u.mi.dwFlags = MOUSEEVENTF_LEFTUP;
                SendInput(1, new[] { inputs[1] }, Marshal.SizeOf(typeof(INPUT)));
            }
        }
    
}
