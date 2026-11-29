using tabuleiro;
using xadrez;
using xadrez_console.tabuleiro;

namespace xadez
{
    class PartidaDeXadrez
    {
        public Tabuleiro tab { get; private set; }
        public int turno { get; private set; }
        public Cor jogadorAtual { get; private set; }
        public bool terminada;
        private HashSet<Peca> pecas;
        private HashSet<Peca> capturadas;
        public bool xeque { get; private set; }

        public PartidaDeXadrez()
        {
            tab = new Tabuleiro(8, 8);
            turno = 1;
            jogadorAtual = Cor.Brancas;
            terminada = false;
            pecas = new HashSet<Peca>();
            capturadas = new HashSet<Peca>();   
            colocarPecas();
        }

        public Peca executarMovimento(Posicao origem, Posicao destino)
        {
            Peca p = tab.retirarPeca(origem);
            p.incrementarQtdMovimentos();
            Peca pecaCapturada = tab.retirarPeca(destino);
            tab.colocarPeca(p, destino);
            if (pecaCapturada != null)
            {
                capturadas.Add(pecaCapturada);
            }

            // #JogadaEspecial Roque pequeno
            if (p is Rei && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = tab.retirarPeca(origemT);
                T.incrementarQtdMovimentos();
                tab.colocarPeca(T, destinoT);
            }
            // #JogadaEspecial Roque grande
            if (p is Rei && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = tab.retirarPeca(origemT);
                T.incrementarQtdMovimentos();
                tab.colocarPeca(T, destinoT);
            }
            return pecaCapturada;
        }

        public void desfazmovimento(Posicao origem, Posicao destino, Peca pecaCapturada)
        {
            Peca p = tab.retirarPeca(destino);
            p.decrementarQtdMovimentos();
            if (pecaCapturada != null)
            {
                tab.colocarPeca(pecaCapturada, destino);
                capturadas.Remove(pecaCapturada);
            }
            tab.colocarPeca(p, origem);
            // #JogadaEspecial Roque pequeno
            if (p is Rei && destino.Coluna == origem.Coluna + 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna + 3);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna + 1);
                Peca T = tab.retirarPeca(destinoT);
                T.decrementarQtdMovimentos();
                tab.colocarPeca(T, origemT);
            }
            // #JogadaEspecial Roque grande
            if (p is Rei && destino.Coluna == origem.Coluna - 2)
            {
                Posicao origemT = new Posicao(origem.Linha, origem.Coluna - 4);
                Posicao destinoT = new Posicao(origem.Linha, origem.Coluna - 1);
                Peca T = tab.retirarPeca(destinoT);
                T.decrementarQtdMovimentos();
                tab.colocarPeca(T, origemT);
            }
        }

        public void realizaJogada(Posicao origem, Posicao destino)
        {
            Peca pecaCapturada = executarMovimento(origem, destino);

            if (estaEmXeque(jogadorAtual)) {
                desfazmovimento(origem, destino, pecaCapturada);
                throw new TabuleiroException("Você não pode se colocar em xeque!");
            }

            if(estaEmXeque(adversaria(jogadorAtual)))
            {
                xeque = true;
            }
            else
            {
                xeque = false;
            }

            if (testeXequemate(adversaria(jogadorAtual)))
            {
                terminada = true;
            }
            else
            {
                turno++;
                mudaJogador();
            }
        }

        public void validarPosicaoDeOrigem(Posicao pos)
        {
            if (tab.peca(pos) == null)
            {
                throw new TabuleiroException("Não existe peça na posição de origem escolhida!");
            }
            if (jogadorAtual != tab.peca(pos).Cor)
            {
                throw new TabuleiroException("A peça de origem escolhida não é sua!");
            }
            if (!tab.peca(pos).existeMovimentosPossiveis())
            {
                throw new TabuleiroException("Não há movimentos possíveis para a peça de origem escolhida!");
            }
        }

        public void validarPosicaoDeDestino(Posicao origem, Posicao destino)
        {
            if (!tab.peca(origem).movimentoPossivel(destino))
            {
                throw new TabuleiroException("Posição de destino inválida!");
            }
        }
        public void mudaJogador()
        {
            if (jogadorAtual == Cor.Brancas)
            {
                jogadorAtual = Cor.Pretas;
            }
            else
            {
                jogadorAtual = Cor.Brancas;
            }
        }
        public HashSet<Peca> pecasCapturadas(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach (Peca x in capturadas)
            {
                if (x.Cor == cor)
                {
                    aux.Add(x);
                }
            }
            return aux;
        }
        public HashSet<Peca> pecasEmJogo(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach (Peca x in pecas)
            {
                if (x.Cor == cor)
                {
                    aux.Add(x);
                }
            }
            aux.ExceptWith(pecasCapturadas(cor));
            return aux;
        }

        private Cor adversaria(Cor cor)
        {
            if (cor == Cor.Brancas)
            {
                return Cor.Pretas;
            }
            else
            {
                return Cor.Brancas;
            }
        }

        private Peca rei(Cor cor)
        {
            foreach (Peca x in pecasEmJogo(cor))
            {
                if (x is Rei)
                {
                    return x;
                }
            }
            return null;
        }

        public bool estaEmXeque(Cor cor)
        {
            Peca R = rei(cor);
            if (R == null)
            {
                throw new TabuleiroException("Não tem rei da cor " + cor + " no tabuleiro!");
            }
            foreach (Peca x in pecasEmJogo(adversaria(cor)))
            {
                bool[,] mat = x.movimentosPossiveis();
                if (mat[R.Posicao.Linha, R.Posicao.Coluna])
                {
                    return true;
                }
            }
            return false;
        }
        public void colocarNovaPeca(char coluna, int linha, Peca peca)
        {
            tab.colocarPeca(peca, new PosicaoXadrez(coluna, linha).toPosicao());
            pecas.Add(peca);
        }
        private void colocarPecas()
        {
            colocarNovaPeca('a', 1, new Torre(Cor.Brancas, tab));
            //colocarNovaPeca('b', 1, new Cavalo(Cor.Brancas, tab));
            //colocarNovaPeca('c', 1, new Bispo(Cor.Brancas, tab));
            //colocarNovaPeca('d', 1, new Dama(Cor.Brancas, tab));
            colocarNovaPeca('e', 1, new Rei(Cor.Brancas, tab, this));
            colocarNovaPeca('f', 1, new Bispo(Cor.Brancas, tab));
            colocarNovaPeca('g', 1, new Cavalo(Cor.Brancas, tab));
            colocarNovaPeca('h', 1, new Torre(Cor.Brancas, tab));
            colocarNovaPeca('a', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('b', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('c', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('d', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('e', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('f', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('g', 2, new Peao(Cor.Brancas, tab));
            colocarNovaPeca('h', 2, new Peao(Cor.Brancas, tab));


            colocarNovaPeca('a', 8, new Torre(Cor.Pretas, tab));
            colocarNovaPeca('c', 8, new Cavalo(Cor.Pretas, tab));
            colocarNovaPeca('b', 8, new Bispo(Cor.Pretas, tab));
            colocarNovaPeca('d', 8, new Dama(Cor.Pretas, tab));
            colocarNovaPeca('e', 8, new Rei(Cor.Pretas, tab, this));
            colocarNovaPeca('g', 8, new Bispo(Cor.Pretas, tab));
            colocarNovaPeca('f', 8, new Cavalo(Cor.Pretas, tab));
            colocarNovaPeca('h', 8, new Torre(Cor.Pretas, tab));
            colocarNovaPeca('a', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('b', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('c', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('d', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('e', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('f', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('g', 7, new Peao(Cor.Pretas, tab));
            colocarNovaPeca('h', 7, new Peao(Cor.Pretas, tab));
        }

        public bool testeXequemate(Cor cor)
        {
            if (!estaEmXeque(cor))
            {
                return false;
            }
            foreach (Peca x in pecasEmJogo(cor))
            {
                bool[,] mat = x.movimentosPossiveis();
                for (int i = 0; i < tab.Linhas; i++)
                {
                    for (int j = 0; j < tab.Colunas; j++)
                    {
                        if (mat[i, j])
                        {
                            Posicao origem = x.Posicao;
                            Posicao destino = new Posicao(i, j);
                            Peca pecaCapturada = executarMovimento(origem, destino);
                            bool testeXeque = estaEmXeque(cor);
                            desfazmovimento(origem, destino, pecaCapturada);
                            if (!testeXeque)
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }
    }
}
