using YMH219_Translator.Models;
using YMH219_Translator.Services;

namespace YMH219_Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _servis = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        Dil[] diller =
        {
            new("Türkçe", "tr"), new("İngilizce", "en"), new("Almanca", "de"),
            new("Fransızca", "fr"), new("İspanyolca", "es"), new("İtalyanca", "it"),
            new("Rusça", "ru"), new("Arapça", "ar")
        };

        cmbKaynak.Items.AddRange(diller);
        cmbHedef.Items.AddRange(diller);
        cmbKaynak.SelectedIndex = 1; 
        cmbHedef.SelectedIndex = 0; 
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        var kaynak = (Dil)cmbKaynak.SelectedItem!;
        var hedef = (Dil)cmbHedef.SelectedItem!;

        btnCevir.Enabled = false;
        lblDurum.Text = "Çevriliyor...";
        txtSonuc.Clear();

        try
        {
            string sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
            txtSonuc.Text = sonuc;
            lblDurum.Text = "Çeviri tamamlandı.";
        }
        catch (ArgumentException ex)   
        {
            lblDurum.Text = "Girdi hatası.";
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (CeviriHatasi ex)       
        {
            lblDurum.Text = "Çeviri başarısız.";
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnCevir.Enabled = true;   
        }
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        (cmbKaynak.SelectedIndex, cmbHedef.SelectedIndex) =
            (cmbHedef.SelectedIndex, cmbKaynak.SelectedIndex);
    }
}