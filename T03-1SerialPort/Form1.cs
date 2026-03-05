using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace T03_1SerialPort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //设置界面控件默认的串口参数
            comboBoxPort.Text = "COM1";//串口号
            comboBoxBaudRate.Text = "9600";//波特率
            comboBoxDataBits.Text = "8";//数据位
            comboBoxParity.Text = "None";//校验位
            comboBoxStopBits.Text = "1";//停止位
        }

        private void buttonOpenClosePort_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen == false)
            {
                // 配置串口参数
                serialPort1.PortName = comboBoxPort.Text;
                serialPort1.BaudRate = Convert.ToInt32(comboBoxBaudRate.Text);
                serialPort1.DataBits = Convert.ToInt16(comboBoxDataBits.SelectedItem);
                serialPort1.Parity = Parity.None;
                serialPort1.StopBits = StopBits.One;

                serialPort1.Open();//打开串口

                buttonOpenClosePort.Text = "关闭串口";
            }
            else
            {
                serialPort1.Close();//关闭串口
                buttonOpenClosePort.Text = "打开串口";
            }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen == true)
            {
                string sendData = textBoxSendData.Text;//从发送文本框获取数据
                serialPort1.Write(sendData);
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = serialPort1.ReadExisting();//接收数据

            //跨线程更新界面，需要Invoke方法
            Invoke((EventHandler)(delegate
            {
                richTextBoxRecieveData.AppendText("接收：" + data + "\n");//显示接收的数据，并换行
                richTextBoxRecieveData.ScrollToCaret();//自动滚动到最下端的数据
            }));
        }
    }
}
