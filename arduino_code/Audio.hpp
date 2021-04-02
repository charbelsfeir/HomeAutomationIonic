#include <alsa/asoundlib.h>
#include <stdio.h>

#define PCM_DEVICE "default"
namespace HomeAutomation
{
    class Audio
    {
    public:
        Audio();
        play(std::string file);

    private:
        unsigned int pcm, tmp, dir;
        unsigned int rate = 44100, channels = 1, seconds = 1;
        snd_pcm_t *pcm_handle;
        snd_pcm_hw_params_t *params;
        snd_pcm_uframes_t frames;
        char *buff;
        int buff_size, loops;
    };
} // namespace HomeAutomation