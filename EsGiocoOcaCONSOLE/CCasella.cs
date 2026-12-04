namespace EsGiocoOcaCONSOLE;
public enum ETipoCasella
{
    Normale,
    Oca,
    Ponte,
    Casa,
    Prigione,
    Labirinto,
    Scheletro
}
public class CCasella
{
    public int NumeroCasella { get; set; }

    public ETipoCasella TipoCasella { get; set; }
    

    public CCasella(int numeroCasella, ETipoCasella tipoCasella)
    {
        NumeroCasella = numeroCasella;
        TipoCasella = tipoCasella;
    }

    public EventHandler? Evento;
    public void SopraCasella() //evoca eventi
    {
        Evento?.Invoke(this, EventArgs.Empty);
    }
}