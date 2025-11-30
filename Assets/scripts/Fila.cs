public class Fila
{
    private UnityEngine.Vector3[] dados = new UnityEngine.Vector3[1000];
    private int inicio = 0;
    private int fim = 0;

    public void Enfileirar(UnityEngine.Vector3 valor)
    {
        dados[fim] = valor;
        fim++;
    }

    public UnityEngine.Vector3 Desenfileirar()
    {
        UnityEngine.Vector3 v = dados[inicio];
        inicio++;
        return v;
    }

    public bool EstaVazia()
    {
        return inicio == fim;
    }
}
