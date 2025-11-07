using System.Drawing.Printing;
using static System.Windows.Forms.LinkLabel;

namespace impressoesDocumentos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PrintDocument p = new PrintDocument();
            //  p.PrintPage += imprimirCupomBobina;
            //p.PrintPage += imprimirPromissoriaBobina;
            p.PrintPage += imprimirSangriaBobina;
            // p.PrintPage += imprimirCarneBobina;
            //if (true)
            //{
            PrintPreviewDialog MyPrintPreviewDialog = new PrintPreviewDialog();
                MyPrintPreviewDialog.Document = p;
                MyPrintPreviewDialog.WindowState = FormWindowState.Maximized;
                MyPrintPreviewDialog.ShowDialog();
            //}
            //else { p.Print(); }

        }
        private void imprimirSangriaBobina(object sender, PrintPageEventArgs e)
        {
            int linha = 1;
            e.Graphics.DrawString("EMPRESA TESTE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("RUA DE SÃO JOÃO, 13", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("SÃO CRISTÓVÃO-ARCOVERDE-PE", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("FONE: 8738210343", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("DATA: " + DateTime.Now.ToString("dd/mm/yyyy"), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Sangria(1º via Gerente)", font(20, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(2, linha));
            linha += 2;
            
            e.Graphics.DrawString("Sangria efetuada no dia 06/11/2025", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Operador.: admin", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Valor 10.00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("OBS.: Sangria teste", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Ass.:__________________________", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Data Impressao.: 06/11/2025 15:05:09", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 2;
            e.Graphics.DrawString("Usuario.: admin", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("-", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("EMPRESA TESTE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("RUA DE SÃO JOÃO, 13", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("SÃO CRISTÓVÃO-ARCOVERDE-PE", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("FONE: 8738210343", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("DATA: " + DateTime.Now.ToString("dd/mm/yyyy"), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Sangria(2º via Caixa)", font(20, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(2, linha));
            linha += 2;

            e.Graphics.DrawString("Sangria efetuada no dia 06/11/2025", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Operador.: admin", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Valor 10.00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("OBS.: Sangria teste", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Ass.:__________________________", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Data Impressao.: 06/11/2025 15:05:09", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 2;
            e.Graphics.DrawString("Usuario.: admin", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("-", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
        }
        private void imprimirPromissoriaBobina(object sender, PrintPageEventArgs e)
        {
            int linha = 1;
            e.Graphics.DrawString("EMPRESA TESTE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("RUA DE SÃO JOÃO, 13", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("SÃO CRISTÓVÃO-ARCOVERDE-PE", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("FONE: 8738210343", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("DATA: " + DateTime.Now.ToString("dd/mm/yyyy"), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 2;
            e.Graphics.DrawString("Nota Promissória", font(20, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 2;
            e.Graphics.DrawString("Estou ciente do debito abaixo relacionado.", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Pelo qual pagarei no vencimento", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("DOC      | ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString(" PARC   | ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            e.Graphics.DrawString(" VENC       | ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(5, linha));
            e.Graphics.DrawString(" VALOR R$ | ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(8, linha));
            e.Graphics.DrawString(" RESTA R$ ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(11, linha));
            linha += 1;
            //IMPRIME PARCELAS AQUI
            for (int i = 1; i <= 5; i++)
            {
                e.Graphics.DrawString("35005   ", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
                e.Graphics.DrawString(i.ToString()+"/5", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
                e.Graphics.DrawString(" 06/12/2025", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(5, linha));
                e.Graphics.DrawString(" 1000,00", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(8, linha));
                e.Graphics.DrawString(" 1000,00", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(11, linha));
                linha += 1;
            }
            //IMPRIME PARCELAS AQUI
         
            linha += 1;
            e.Graphics.DrawString("Total do débito: R$ 5000,00", font(13, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(2, linha));
            linha += 2;

            e.Graphics.DrawString("Ass:_______________________________________________", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("1-CLIENTE BOLETO", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("CPF.:470.468.020.76", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Endereço.:RUA JOSÉ ALEXANDRE SOBRINHO", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Bairro.:SÂO MIGUEL", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Cidade.:ARCOVERDE - PE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;


            e.Graphics.DrawString("Data Impressao.: 06/11/2025 15:04:02", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Usuario.: admin", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
        }
        private void imprimirCarneBobina(object sender, PrintPageEventArgs e)
        {
            int linha = 1;
            for (int i = 1; i <= 5; i++) 
            {             
            e.Graphics.DrawString("EMPRESA TESTE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("CNPJ: 06.895.599/0001-00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Cliente: 1 - CLIENTE BOLETO", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;           
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("DOC:710", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Valor:R$ 100,00", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Data Compra: 06/11/2025", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Vencimento: 06/12/2025", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Pacela: "+i.ToString(), font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Juros:_______________VR. PAG:____________", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("após 1 dias do venc. Serão cobrado 0,33% ao", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("dia de juros.", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 2;
            e.Graphics.DrawString("Data Impressao.: 06/11/2025 15:03:31", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Usuario.: admin", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            }
        }
        private void imprimirCupomBobina(object sender, PrintPageEventArgs e)
        {
            int linha = 1;
            
            e.Graphics.DrawString("EMPRESA TESTE", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("RUA DE SÃO JOÃO, 13", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3,linha));
            linha += 1;
            e.Graphics.DrawString("SÃO CRISTÓVÃO-ARCOVERDE-PE", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("FONE: 8738210343", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("DATA: "+DateTime.Now.ToString("dd/mm/yyyy"), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("DOC.:710", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Vendedor.:não informado", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Data.:06/11/2025", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Cliente: 1 - CLIENTE BOLETO", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("470.468.020.76", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("RUA JOSÉ ALEXANDRE SOBRINHO, 144", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("SÂO MIGUEL - ARCOVERDE - PE", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("(87)3822-3640", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Descrição | Und | Qtd | Preço | Ds$ | Total", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            //IMPRIME OS ITENS AQUI
            for (int i = 0; i < 17; i++)
            {
                e.Graphics.DrawString("000"+i.ToString()+" - PRODUTO TESTE 000"+i.ToString(), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
                linha += 1;
                e.Graphics.DrawString("UNI| 1,00|R$ 10,00|R$ 0,00|R$ 10,00" + i.ToString(), font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
                linha += 2;
            }
            //IMPRIME OS ITENS AQUI
            e.Graphics.DrawString("T. BRUTO.: R$ 10,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString("PAGO.: R$ 10,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(8, linha));
            e.Graphics.DrawString("(-)DESC.: R$ 0,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(13, linha));
            linha += 1;
            e.Graphics.DrawString("(+)ENC.:R$ 0,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString("TROCO.:R$ 0,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(8, linha));
            e.Graphics.DrawString("T. Liq.:R$ 10,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(13, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("PG |", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString("VENCIMENTO |", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            e.Graphics.DrawString("VALOR", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(7, linha));
            linha += 1;
            //IMPRIME OS PAGAMENTO AQUI
            e.Graphics.DrawString("CR", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString("06/12/2025", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            e.Graphics.DrawString("R$ 10,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(7, linha));
            
            linha += 1;
            e.Graphics.DrawString("CR", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            e.Graphics.DrawString("06/11/2026", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(3, linha));
            e.Graphics.DrawString("R$ 10,00", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(7, linha));
            //IMPRIME OS PAGAMENTOS AQUI
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("*** SEM VALOR FISCAL ***", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(3, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("recebi as mercadorias constantes no pedido acima em", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("___/___/_____ e não tenho nada a reclamar.", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", font(10, FontStyle.Bold), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Data Impressao.: 06/11/2025 15:03:05", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;
            e.Graphics.DrawString("Usuario.: admin", font(10, FontStyle.Regular), fontCor(Color.Black), ColunaXLinha(1, linha));
            linha += 1;

        }
        private Point ColunaXLinha(int coluna, int linha)
        {
            return new Point(20 * coluna, 20 * linha);
        } 
        private Font font(int tamanho, FontStyle estilo)
        {
            return new Font("Arial", tamanho, estilo, GraphicsUnit.Pixel);
        }
        private SolidBrush fontCor(Color cor)
        {
            return new SolidBrush(cor);
        }
      

    }
}
