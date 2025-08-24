using Global.BaseForms.MessageBoxCustom;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

public class Msg
{
    public static bool MsgBoxResult(string msg)
    {
        MsResult frm = new MsResult(msg);
        frm.ShowDialog();
        return frm.Result;

    }

    public static void Alart(AlartType alartType, string msg = "", int width = 550, int height = 68)
    {
        MsAlart frm = Application.OpenForms["MsAlart"] as MsAlart;
        if (frm != null)
        {
            if (frm.InvokeRequired)
            {
                frm.Invoke((MethodInvoker)delegate () { frm.Close(); });
            }
            else
            {

            frm.Close();
            }
            Thread.Sleep(200);
        }
         frm = new MsAlart();
       
        switch (alartType)
        {
            case AlartType.Save:
                msg = msg == "" ? "تم الحفظ بنجاح" : msg;
                frm.charSet = "f00c";
                break;
            case AlartType.Update:
                msg = msg == "" ? "تم التعديل بنجاح" : msg;
                frm.charSet = "f00c";
                break;
            case AlartType.Error:
                msg = msg == "" ? "هناك مشكلة" : msg;
                frm.charSet = "f00d";
                break;
            case AlartType.help:
                msg = msg == "" ? "للنقل بين الادوات اضغط علي  انتر || F2 للحفظ اضغط علي  || Esc للخروج من هذه الشاشة اضغط علي " : msg;
                frm.charSet = "f128";
                break;

        }

        var size = TextRenderer.MeasureText(msg, frm.Font, new Size(550, 68), TextFormatFlags.WordBreak);
        frm.Width = size.Width+200;
        frm.Height = size.Height + 50;
        frm.AlartType = alartType;

        frm.message = msg;

        frm.Show();


    }
}
