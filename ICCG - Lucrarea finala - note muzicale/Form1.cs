using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Threading;
using System.Windows.Forms;

namespace ICCG___Lucrarea_finala___note_muzicale
{
    public partial class Form1 : Form
    {
        System.Drawing.Graphics desen;
        System.Random n;
        System.Drawing.Pen creion_albastru;
        System.Drawing.Pen creion_negru;
        System.Drawing.SolidBrush pensula_neagra;
        System.Drawing.SolidBrush radiera;
        System.Drawing.Font font_arial;

        int nr_note, x_port = 20, y_port = 20, d_note = 60, x_nota = 0, y_nota, x_cursor, y_cursor, nr_cursor, nr_sunet, pauza;
        double sunet;
        string[] note = new string[] { "Do", "Re", "Mi", "Fa", "Sol", "La", "Si", "Do2", "Si", "La", "Sol", "Fa", "Mi", "Re", "Do","Si","Si","La","Do","Do2" };
        double[] frecvente = new double[40];

        private void timer2_Tick(object sender, System.EventArgs e)
        {
            if (frecvente[nr_sunet] != 0)
            {
                if (pauza % 12 == 0)
                {
                    PlayFrequency(frecvente[nr_sunet], 200);
                    nr_sunet++;
                }
                pauza++;
            }
            else timer2.Enabled = false;

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            timer1.Enabled = true;
            pictureBox1.Visible = true;
            timer2.Enabled = true;
            nr_note = note.Length;
            x_cursor = 20;
            y_cursor = 20;
            nr_cursor = 0;
            nr_sunet = 0;
            pauza = 0;


        }

        private void timer1_Tick(object sender, System.EventArgs e)
        {
            if (nr_cursor < note.Length * 12)
            {
                if (x_cursor <= Width - 33)
                {
                    pictureBox1.Location = new System.Drawing.Point(x_cursor + 20, y_cursor);
                    x_cursor += 5;
                }
                else
                {
                    y_cursor = y_cursor + 150;
                    x_cursor = 10;

                }
                nr_cursor++;

            }
            else timer1.Enabled = false;

        }

        private void PlayFrequency(double frequency, int duration)
        {
            WaveOutEvent waveOut = new WaveOutEvent(); // Initialize WaveOutEvent

            // Generate a sine wave provider
            SignalGenerator provider = new SignalGenerator()
            {
                Gain = 0.5, // Amplitude
                Frequency = (float)frequency,
                Type = SignalGeneratorType.Sin
            };

            waveOut.Init(provider.ToWaveProvider()); // Initialize the WaveOutEvent with the provider
            waveOut.Play(); // Start playing the sound

            // Sleep for the duration of the sound
            Thread.Sleep(duration);

            waveOut.Stop(); // Stop playing
            waveOut.Dispose(); // Dispose of the WaveOutEvent
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            desen = this.CreateGraphics();
            n = new System.Random();
            creion_albastru = new System.Drawing.Pen(System.Drawing.Color.DarkBlue);
            creion_negru = new System.Drawing.Pen(System.Drawing.Color.Black);
            pensula_neagra = new System.Drawing.SolidBrush(System.Drawing.Color.Black);
            radiera = new System.Drawing.SolidBrush(this.BackColor);
            font_arial = new System.Drawing.Font("Arial", 12);

            portativ();
            note_mus();

            y_port = 20;

        }

        void portativ()
        {
            nr_note = note.Length;
            while (nr_note > 0)
            {
                if (nr_note > Width / d_note)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        desen.DrawLine(creion_albastru, x_port, y_port + 20 * i, Width - 40, y_port + 20 * i);
                    }
                    nr_note = nr_note - Width / d_note;
                    y_port = y_port + 150;
                }
                else
                {
                    for (int i = 0; i < 5; i++)
                    {
                        desen.DrawLine(creion_albastru, x_port, y_port + 20 * i, nr_note * d_note, y_port + 20 * i);
                    }
                    nr_note = nr_note - Width / d_note;
                    y_port = y_port + 150;

                }
            }
        }

        void note_mus()
        {
            int l = 0, k = 0;  //Pozitia notei in vector
            nr_note = note.Length;
            while (nr_note > 0)
            {
                if (nr_note > Width / d_note)
                {
                    for (int i = 0; i < Width / d_note; i++)
                    {
                        id_note(note[k]);
                        frecvente[k] = sunet;

                        //Design-ul notei
                        desen.FillEllipse(pensula_neagra, 25 + x_nota, y_nota + l, 25, 20);
                        if (note[k] == "Do")
                        {
                            desen.DrawLine(creion_negru, 20 + x_nota, y_nota + l + 10, 55 + x_nota, y_nota + l + 10);

                        }
                        if (y_nota > 50)
                        {
                            desen.DrawLine(creion_negru, 50 + x_nota, y_nota + l + 10, 50 + x_nota, y_nota + l - 30);
                        }
                        else
                        {
                            desen.DrawLine(creion_negru, 25 + x_nota, y_nota + l + 10, 25 + x_nota, y_nota + l + 50);

                        }

                        k += 1;
                        x_nota += d_note;
                    }
                    nr_note = nr_note - Width / d_note;
                    l += 150;
                    x_nota = 0;

                }

                else
                {
                    for (int i = 0; i < nr_note; i++)
                    {
                        id_note(note[k]);
                        frecvente[k] = sunet;

                        //Design-ul notei
                        desen.FillEllipse(pensula_neagra, 25 + i * d_note, y_nota + l, 25, 20);
                        if (note[k] == "Do")
                        {
                            desen.DrawLine(creion_negru, 20 + x_nota, y_nota + l + 10, 55 + x_nota, y_nota + l + 10);

                        }

                        if (y_nota > 50)
                        {
                            desen.DrawLine(creion_negru, 50 + x_nota, y_nota + l + 10, 50 + x_nota, y_nota + l - 30);
                        }
                        else
                        {
                            desen.DrawLine(creion_negru, 25 + x_nota, y_nota + l + 10, 25 + x_nota, y_nota + l + 50);

                        }

                        k += 1;
                        x_nota += d_note;
                    }
                    nr_note = nr_note - Width / d_note;
                    l += 150;
                    x_nota = 0;

                }
            }
        }

        void id_note(string nota)
        {

            switch (nota)
            {
                case "Do":
                    {
                        sunet = 261.63;
                        y_nota = 110;

                    }
                    break;

                case "Re":
                    {
                        sunet = 293.66;
                        y_nota = 100;

                    }
                    break;

                case "Mi":
                    {
                        sunet = 329.63;
                        y_nota = 90;

                    }
                    break;

                case "Fa":
                    {
                        sunet = 349.23;
                        y_nota = 80;

                    }
                    break;

                case "Sol":
                    {
                        sunet = 392.00;
                        y_nota = 70;

                    }
                    break;

                case "La":
                    {
                        sunet = 440.00;
                        y_nota = 60;

                    }
                    break;

                case "Si":
                    {
                        sunet = 493.88;
                        y_nota = 50;

                    }
                    break;

                case "Do2":
                    {
                        sunet = 523.25;
                        y_nota = 40;

                    }
                    break;

                default:
                    break;

            }


        }
    }
}
