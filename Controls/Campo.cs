namespace TrabalhoTaffeV2.Controls;

// Rótulo + campo arredondado: o bloco que se repetia em todas as telas de exercício.
// Uso no XAML: <c:Campo x:Name="peso" Rotulo="PESO (KG)" Placeholder="Ex.: 70" TextChanged="Atualizar" />
public class Campo : VerticalStackLayout
{
    readonly Label rotulo = new() { Style = (Style)Application.Current.Resources["Rotulo"] };
    readonly Entry entry = new() { Keyboard = Keyboard.Numeric };

    public Campo()
    {
        Children.Add(rotulo);
        Children.Add(new Border { Style = (Style)Application.Current.Resources["Campo"], Content = entry });
    }

    public string Rotulo { get => rotulo.Text; set => rotulo.Text = value; }
    public string Placeholder { get => entry.Placeholder; set => entry.Placeholder = value; }
    public string Text { get => entry.Text; set => entry.Text = value; }
    public int MaxLength { get => entry.MaxLength; set => entry.MaxLength = value; }
    public Keyboard Keyboard { get => entry.Keyboard; set => entry.Keyboard = value; }

    public event EventHandler<TextChangedEventArgs> TextChanged
    {
        add => entry.TextChanged += value;
        remove => entry.TextChanged -= value;
    }
}
