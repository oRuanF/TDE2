namespace MathGame
{
    public partial class MainPage : ContentPage
    {

        int nivel = 1;

        int iLB1 = 0;
        int iLB2 = 0; int iLB3 = 0;
        float fR = 0.0f;

        int iAcertouCont = 0;
        int iErrouCont = 0;

        int iQuestao = 1;
        int iPontuacao = 0;

        int iTempo = 30;

        bool bRespondendo = true;

        Random rand = new Random();

        IDispatcherTimer timer;

        public MainPage()
        {
            InitializeComponent();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            GerarJogo();
        }


        private async void btOK_Clicked(object sender, EventArgs e)
        {
            if (!bRespondendo)
                return;

            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("ERROR", "Digite um número válido!", "OK");
                return;
            }

            bRespondendo = false;
            timer.Stop();

            // Testa se o valor digitado pelo usuário acertou o resultado da equação
            if (fResult == fR)
            {
                iAcertouCont++;

                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);

                imR.Source = "win.png";

                // Pontuação de acordo com o nível
                switch (nivel)
                {
                    case 1:
                        iPontuacao += 10;
                        break;

                    case 2:
                        iPontuacao += 20;
                        break;

                    case 3:
                        iPontuacao += 30;
                        break;
                }

                // Bônus pela velocidade
                iPontuacao += iTempo;

                lbPontuacao.Text = "Pontuação: " + Convert.ToString(iPontuacao);
            }
            else
            {
                iErrouCont++;

                lbErrou.Text = "Erros: " + Convert.ToString(iErrouCont);

                imR.Source = "loose.png";
            }

            await Task.Delay(1500);

            imR.Source = "question.png";

            // Verifica se acabou a partida
            if (iQuestao >= 10)
            {
                timer.Stop();

                await DisplayAlertAsync(
                    "Fim da partida",
                    "Você terminou as 10 questões!\n\n" +
                    "Acertos: " + iAcertouCont + "\n" +
                    "Erros: " + iErrouCont + "\n" +
                    "Pontuação: " + iPontuacao,
                    "OK");

                return;
            }

            iQuestao++;

            GerarJogo();
        }


        private async void Timer_Tick(object sender, EventArgs e)
        {
            if (!bRespondendo)
                return;

            iTempo--;

            lbTempo.Text = "Tempo: " + Convert.ToString(iTempo) + "s";

            prTempo.Progress = (double)iTempo / 30;

            if (iTempo <= 0)
            {
                timer.Stop();

                bRespondendo = false;

                iErrouCont++;

                lbErrou.Text = "Erros: " + Convert.ToString(iErrouCont);

                imR.Source = "loose.png";

                await Task.Delay(1500);

                imR.Source = "question.png";

                if (iQuestao >= 10)
                {
                    await DisplayAlertAsync(
                        "Fim da partida",
                        "Você terminou as 10 questões!\n\n" +
                        "Acertos: " + iAcertouCont + "\n" +
                        "Erros: " + iErrouCont + "\n" +
                        "Pontuação: " + iPontuacao,
                        "OK");

                    return;
                }

                iQuestao++;

                GerarJogo();
            }
        }


        private void btFacil_Clicked(object sender, EventArgs e)
        {
            nivel = 1;

            NovaPartida();
        }


        private void btMedio_Clicked(object sender, EventArgs e)
        {
            nivel = 2;

            NovaPartida();
        }


        private void btDificil_Clicked(object sender, EventArgs e)
        {
            nivel = 3;

            NovaPartida();
        }


        private void NovaPartida()
        {
            timer.Stop();

            iAcertouCont = 0;
            iErrouCont = 0;

            iQuestao = 1;
            iPontuacao = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontuacao.Text = "Pontuação: 0";

            GerarJogo();
        }


        private void GerarJogo()
        {
            int limite = 10;

            switch (nivel)
            {
                case 1:
                    limite = 10;
                    break;

                case 2:
                    limite = 50;
                    break;

                case 3:
                    limite = 100;
                    break;
            }

            // Sorteia a operação
            iLB2 = rand.Next(1, 5);

            // Gera os números
            switch (iLB2)
            {
                case 1:
                    // Adição
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 + iLB3;

                    lb2.Text = "+";
                    break;


                case 2:
                    // Subtração
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 - iLB3;

                    lb2.Text = "-";
                    break;


                case 3:
                    // Multiplicação
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 * iLB3;

                    lb2.Text = "x";
                    break;


                case 4:
                    // Divisão exata
                    iLB3 = rand.Next(1, limite + 1);

                    int resultado = rand.Next(1, limite + 1);

                    iLB1 = iLB3 * resultado;

                    // Garante que o primeiro número fique dentro do limite
                    while (iLB1 > limite)
                    {
                        iLB3 = rand.Next(1, limite + 1);
                        resultado = rand.Next(1, limite + 1);

                        iLB1 = iLB3 * resultado;
                    }

                    fR = iLB1 / iLB3;

                    lb2.Text = "÷";
                    break;
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";

            // Atualiza questão
            lbQuestao.Text = "Questão " + Convert.ToString(iQuestao) + " de 10";

            // Reinicia o tempo
            iTempo = 30;

            lbTempo.Text = "Tempo: 30s";

            prTempo.Progress = 1;

            bRespondendo = true;

            timer.Start();
        }
    }
}
namespace MathGame
{
    public partial class MainPage : ContentPage
    {

        int nivel = 1;

        int iLB1 = 0;
        int iLB2 = 0; int iLB3 = 0;
        float fR = 0.0f;

        int iAcertouCont = 0;
        int iErrouCont = 0;

        int iQuestao = 1;
        int iPontuacao = 0;

        int iTempo = 30;

        bool bRespondendo = true;

        Random rand = new Random();

        IDispatcherTimer timer;

        public MainPage()
        {
            InitializeComponent();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            GerarJogo();
        }


        private async void btOK_Clicked(object sender, EventArgs e)
        {
            if (!bRespondendo)
                return;

            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("ERROR", "Digite um número válido!", "OK");
                return;
            }

            bRespondendo = false;
            timer.Stop();

            // Testa se o valor digitado pelo usuário acertou o resultado da equação
            if (fResult == fR)
            {
                iAcertouCont++;

                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);

                imR.Source = "win.png";

                // Pontuação de acordo com o nível
                switch (nivel)
                {
                    case 1:
                        iPontuacao += 10;
                        break;

                    case 2:
                        iPontuacao += 20;
                        break;

                    case 3:
                        iPontuacao += 30;
                        break;
                }

                // Bônus pela velocidade
                iPontuacao += iTempo;

                lbPontuacao.Text = "Pontuação: " + Convert.ToString(iPontuacao);
            }
            else
            {
                iErrouCont++;

                lbErrou.Text = "Erros: " + Convert.ToString(iErrouCont);

                imR.Source = "loose.png";
            }

            await Task.Delay(1500);

            imR.Source = "question.png";

            // Verifica se acabou a partida
            if (iQuestao >= 10)
            {
                timer.Stop();

                await DisplayAlertAsync(
                    "Fim da partida",
                    "Você terminou as 10 questões!\n\n" +
                    "Acertos: " + iAcertouCont + "\n" +
                    "Erros: " + iErrouCont + "\n" +
                    "Pontuação: " + iPontuacao,
                    "OK");

                return;
            }

            iQuestao++;

            GerarJogo();
        }


        private async void Timer_Tick(object sender, EventArgs e)
        {
            if (!bRespondendo)
                return;

            iTempo--;

            lbTempo.Text = "Tempo: " + Convert.ToString(iTempo) + "s";

            prTempo.Progress = (double)iTempo / 30;

            if (iTempo <= 0)
            {
                timer.Stop();

                bRespondendo = false;

                iErrouCont++;

                lbErrou.Text = "Erros: " + Convert.ToString(iErrouCont);

                imR.Source = "loose.png";

                await Task.Delay(1500);

                imR.Source = "question.png";

                if (iQuestao >= 10)
                {
                    await DisplayAlertAsync(
                        "Fim da partida",
                        "Você terminou as 10 questões!\n\n" +
                        "Acertos: " + iAcertouCont + "\n" +
                        "Erros: " + iErrouCont + "\n" +
                        "Pontuação: " + iPontuacao,
                        "OK");

                    return;
                }

                iQuestao++;

                GerarJogo();
            }
        }


        private void btFacil_Clicked(object sender, EventArgs e)
        {
            nivel = 1;

            NovaPartida();
        }


        private void btMedio_Clicked(object sender, EventArgs e)
        {
            nivel = 2;

            NovaPartida();
        }


        private void btDificil_Clicked(object sender, EventArgs e)
        {
            nivel = 3;

            NovaPartida();
        }


        private void NovaPartida()
        {
            timer.Stop();

            iAcertouCont = 0;
            iErrouCont = 0;

            iQuestao = 1;
            iPontuacao = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontuacao.Text = "Pontuação: 0";

            GerarJogo();
        }


        private void GerarJogo()
        {
            int limite = 10;

            switch (nivel)
            {
                case 1:
                    limite = 10;
                    break;

                case 2:
                    limite = 50;
                    break;

                case 3:
                    limite = 100;
                    break;
            }

            // Sorteia a operação
            iLB2 = rand.Next(1, 5);

            // Gera os números
            switch (iLB2)
            {
                case 1:
                    // Adição
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 + iLB3;

                    lb2.Text = "+";
                    break;


                case 2:
                    // Subtração
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 - iLB3;

                    lb2.Text = "-";
                    break;


                case 3:
                    // Multiplicação
                    iLB1 = rand.Next(1, limite + 1);
                    iLB3 = rand.Next(1, limite + 1);

                    fR = iLB1 * iLB3;

                    lb2.Text = "x";
                    break;


                case 4:
                    // Divisão exata
                    iLB3 = rand.Next(1, limite + 1);

                    int resultado = rand.Next(1, limite + 1);

                    iLB1 = iLB3 * resultado;

                    // Garante que o primeiro número fique dentro do limite
                    while (iLB1 > limite)
                    {
                        iLB3 = rand.Next(1, limite + 1);
                        resultado = rand.Next(1, limite + 1);

                        iLB1 = iLB3 * resultado;
                    }

                    fR = iLB1 / iLB3;

                    lb2.Text = "÷";
                    break;
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";

            // Atualiza questão
            lbQuestao.Text = "Questão " + Convert.ToString(iQuestao) + " de 10";

            // Reinicia o tempo
            iTempo = 30;

            lbTempo.Text = "Tempo: 30s";

            prTempo.Progress = 1;

            bRespondendo = true;

            timer.Start();
        }
    }
}