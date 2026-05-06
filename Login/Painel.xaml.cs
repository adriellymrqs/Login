using System.Windows;
using System.Windows.Media.Imaging;

namespace Login;

public partial class Painel : Window
{
    private int tempoMaximo = 30;
    public Painel()
    {
        InitializeComponent();
    }

    
    private void BotaoBuscarImagem(object sender, RoutedEventArgs e)
    {
        var nomeEstudante= tbEstudanteNome.Text;

        // Estrutura Switch-case

        switch (nomeEstudante.ToLower())
        {
            case "adrielly":
                ImageAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQmzkRj7HC6D5LYYC8fo59eViow0VqEUVf_lw&s");
                break;

            case "rebecca":
                ImageAluna.Source = CriarImagem("https://ovicio.com.br/wp-content/uploads/sylveon.jpg");
                break;

            case "joyce":
                ImageAluna.Source =
                    CriarImagem(
                        "https://deliriumnerd.com/wp-content/uploads/2022/11/As-mudancas-entre-os-pares-romanticos-do-Homem-Aranha.jpg");
                break;

            case "fernanda":
                ImageAluna.Source = CriarImagem("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRk-IHzw6jxGOaWUrgNlpTtrWLCB31bJ8gZxw&s");
                break;

            case "sanches":
                ImageAluna.Source =
                    CriarImagem(
                        "https://www.eltonbrunetti.com.br/wp-content/uploads/2021/04/quadro-Onca-e-Pantera-Negra-80x100-cm-Elton-Brunetii-jpg.webp");
                break;

            case "sarah":
                ImageAluna.Source = CriarImagem("https://petanjo.com/blog/wp-content/uploads/2023/05/shih-tzu-15.jpg");
                break;

            case "rebeca":
                ImageAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQGP4icqlLNilqE0k_Lvqp1JHwafj-nxp0S_w&s");
                break;

            case "yatra":
                ImageAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQtd75JSyHJvenvX7xgEsGIoP5J70aR2toRDg&s");
                break;

            case "isabela":
                ImageAluna.Source =
                    CriarImagem("https://wallpapers.com/images/hd/lonely-arctic-white-fox-gw7o475pjp3o6yeu.jpg");
                break;
        }
    }

    private static BitmapImage CriarImagem(string url)
    {
        var imagemBitmap = new BitmapImage();
        imagemBitmap.BeginInit();
        imagemBitmap.UriSource = new Uri(url);
        imagemBitmap.EndInit();
        return imagemBitmap;
    }
    
    private async void GerenciarContagemRegressiva()
    {
        int contador = 0;
        while (contador < tempoMaximo)
        {
            await Task.Delay(1000);
            contador++;
            displayTemporizador.Text = $"Contagem Regressiva: {tempoMaximo - contador}s";
        }
        
        this.Close();
    }

    private void QuandoJanelaAbrir(object sender, RoutedEventArgs e)
    {
        GerenciarContagemRegressiva();
    }
}