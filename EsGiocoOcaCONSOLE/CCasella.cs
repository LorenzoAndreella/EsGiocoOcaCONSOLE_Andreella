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

    public event EventHandler? EventoOca;
    public event EventHandler? EventoPonte;
    public event EventHandler? EventoCasa;
    public event EventHandler? EventoPrigione;
    public event EventHandler? EventoLabirinto;
    public event EventHandler? EventoScheletro;
    public void SopraCasella() //evoca eventi
    {
        switch (TipoCasella)
        {
            case ETipoCasella.Oca:
                EventoOca?.Invoke(this, EventArgs.Empty);
                break;
            case ETipoCasella.Ponte:
                EventoPonte?.Invoke(this, EventArgs.Empty);
                break;
            case ETipoCasella.Casa:
                EventoCasa?.Invoke(this, EventArgs.Empty);
                break;
            case ETipoCasella.Prigione:
                EventoPrigione?.Invoke(this, EventArgs.Empty);
                break;
            case ETipoCasella.Labirinto:
                EventoLabirinto?.Invoke(this, EventArgs.Empty);
                break;
            case ETipoCasella.Scheletro:
                EventoScheletro?.Invoke(this, EventArgs.Empty);
                break;
        }
    }
}