# Silero v5 для SS14 TTS.
#
# База — готовый образ ss14-tts (API: /health, /voices, /tts), в который уже
# положен model.pt от silero v5_ru (14.5 ГБ, поэтому не копируем модель, а
# переиспользуем существующий образ).
#
# Патч трогает только /workspace/ss14tts.py:
#   * ogg кодируется ffmpeg (libsndfile в образе собран без vorbis);
#   * голос "random" разворачивается в случайный из доступных (в v5 его нет).
FROM uu-tts-v5-ready:latest

COPY patch_tts.py /tmp/patch_tts.py
RUN /opt/conda/bin/python /tmp/patch_tts.py && rm -f /tmp/patch_tts.py

WORKDIR /workspace

# База оставила ENTRYPOINT ["pip3"] после ручной установки пакетов — сбрасываем.
ENTRYPOINT ["python"]
CMD ["wsgi.py"]

EXPOSE 5000
