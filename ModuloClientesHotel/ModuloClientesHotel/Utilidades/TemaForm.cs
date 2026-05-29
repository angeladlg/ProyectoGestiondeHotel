using System.Drawing;
using System.Windows.Forms;

namespace GestionDeHotel.Utilidades
{
    public class TemaForm
    {
        public static void AplicarTema(Form frm)
        {
            // FORMULARIO
            frm.BackColor = Color.FromArgb(10, 61, 43);

            frm.ForeColor = Color.White;

            frm.Font = new Font("Segoe UI", 10);

            frm.StartPosition =
                FormStartPosition.CenterScreen;

            AplicarControles(frm.Controls);
        }

        private static void AplicarControles(
            Control.ControlCollection controles)
        {
            foreach (Control c in controles)
            {
                // BOTONES

                if (c is Button btn)
                {
                    btn.BackColor =
                        Color.FromArgb(181, 159, 104);

                    btn.ForeColor = Color.White;

                    btn.FlatStyle = FlatStyle.Flat;

                    btn.FlatAppearance.BorderSize = 0;

                    btn.Height = 40;

                    btn.Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold);
                }

                // TEXTBOX

                else if (c is TextBox txt)
                {
                    txt.BackColor =
                        Color.FromArgb(20, 75, 55);

                    txt.ForeColor = Color.White;

                    txt.BorderStyle =
                        BorderStyle.FixedSingle;

                    txt.Font = new Font(
                        "Segoe UI",
                        10);
                }


                // LABELS

                else if (c is Label lbl)
                {
                    lbl.ForeColor = Color.White;

                    lbl.Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold);
                }


                // COMBOBOX

                else if (c is ComboBox cmb)
                {
                    cmb.BackColor =
                        Color.FromArgb(20, 75, 55);

                    cmb.ForeColor = Color.White;

                    cmb.Font = new Font(
                        "Segoe UI",
                        10);

                    cmb.FlatStyle = FlatStyle.Flat;
                }


                // DATAGRIDVIEW

                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor =
                        Color.FromArgb(15, 55, 40);

                    dgv.DefaultCellStyle.BackColor =
                        Color.FromArgb(20, 75, 55);

                    dgv.DefaultCellStyle.ForeColor =
                        Color.White;

                    dgv.ColumnHeadersDefaultCellStyle.BackColor =
                        Color.FromArgb(181, 159, 104);

                    dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                        Color.Black;

                    dgv.EnableHeadersVisualStyles = false;
                }


                // GROUPBOX

                else if (c is GroupBox gb)
                {
                    gb.ForeColor = Color.White;

                    gb.BackColor =
                        Color.FromArgb(10, 61, 43);

                    gb.Font = new Font(
                        "Segoe UI",
                        10,
                        FontStyle.Bold);
                }


                // PANEL

                else if (c is Panel pnl)
                {
                    pnl.BackColor =
                        Color.FromArgb(15, 55, 40);
                }

                // TABCONTROL

                else if (c is TabControl tab)
                {
                    tab.BackColor =
                        Color.FromArgb(10, 61, 43);

                    tab.ForeColor = Color.White;
                }

                // TABPAGE

                else if (c is TabPage page)
                {
                    page.BackColor =
                        Color.FromArgb(10, 61, 43);

                    page.ForeColor = Color.White;
                }

                // RECURSIVO

                if (c.HasChildren)
                {
                    AplicarControles(c.Controls);
                }
            }
        }
    }
}
