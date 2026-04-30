using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управление световыми приборами автомобиля: фарами, стоп-сигналами и поворотниками.
/// Поворотники мигают с периодом 0.5 с и взаимно отключают друг друга при переключении.
/// </summary>
public class LightCar : MonoBehaviour
{
    /// <summary>GameObject передних фар. Включается клавишей H, выключается клавишей G.</summary>
    public GameObject Forward;

    /// <summary>GameObject стоп-сигналов. Активен при удержании S или Пробела.</summary>
    public GameObject Back;

    /// <summary>GameObject правого поворотника. Мигает при активном правом сигнале.</summary>
    public GameObject Turnsignal_R;

    /// <summary>GameObject левого поворотника. Мигает при активном левом сигнале.</summary>
    public GameObject Turnsignal_L;

    /// <summary>Ссылка на текущую клавиатуру из Input System.</summary>
    private Keyboard kb;

    /// <summary>Флаг активности правого поворотника.</summary>
    private bool isRightSignalOn = false;

    /// <summary>Флаг активности левого поворотника.</summary>
    private bool isLeftSignalOn = false;

    /// <summary>Флаг включения передних фар.</summary>
    private bool forwardOn = false;

    /// <summary>Флаг активности стоп-сигнала.</summary>
    private bool backOn = false;

    /// <summary>Скрывает все световые объекты и получает ссылку на текущую клавиатуру.</summary>
    private void Start()
    {
        SafeSetActive(Forward, false);
        SafeSetActive(Back, false);
        SafeSetActive(Turnsignal_R, false);
        SafeSetActive(Turnsignal_L, false);
        kb = Keyboard.current;
        if (kb == null)
        {
        }
    }

    /// <summary>
    /// Опрашивает клавиатуру каждый кадр и обновляет состояние световых приборов.
    /// </summary>
    void Update()
    {
        if (kb == null)
            return;

        if (kb.hKey.wasPressedThisFrame)
            forwardOn = true;
        if (kb.gKey.wasPressedThisFrame)
            forwardOn = false;

        if (kb.sKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
            backOn = true;
        if (kb.sKey.wasReleasedThisFrame || kb.spaceKey.wasReleasedThisFrame)
            backOn = false;

        if (kb.eKey.wasPressedThisFrame)
            ToggleRightSignal();

        if (kb.qKey.wasPressedThisFrame)
            ToggleLeftSignal();

        SafeSetActive(Forward, forwardOn);
        SafeSetActive(Back, backOn);
    }

    /// <summary>
    /// Переключает правый поворотник. При включении отключает левый, если тот был активен.
    /// </summary>
    void ToggleRightSignal()
    {
        if (!isRightSignalOn)
        {
            if (isLeftSignalOn)
            {
                isLeftSignalOn = false;
                CancelInvoke(nameof(BlinkLeftSignal));
                SafeSetActive(Turnsignal_L, false);
            }
            isRightSignalOn = true;
            InvokeRepeating(nameof(BlinkRightSignal), 0f, 0.5f);
        }
        else
        {
            isRightSignalOn = false;
            CancelInvoke(nameof(BlinkRightSignal));
            SafeSetActive(Turnsignal_R, false);
        }
    }

    /// <summary>
    /// Переключает левый поворотник. При включении отключает правый, если тот был активен.
    /// </summary>
    void ToggleLeftSignal()
    {
        if (!isLeftSignalOn)
        {
            if (isRightSignalOn)
            {
                isRightSignalOn = false;
                CancelInvoke(nameof(BlinkRightSignal));
                SafeSetActive(Turnsignal_R, false);
            }
            isLeftSignalOn = true;
            InvokeRepeating(nameof(BlinkLeftSignal), 0f, 0.5f);
        }
        else
        {
            isLeftSignalOn = false;
            CancelInvoke(nameof(BlinkLeftSignal));
            SafeSetActive(Turnsignal_L, false);
        }
    }

    /// <summary>Инвертирует видимость правого поворотника. Вызывается InvokeRepeating каждые 0.5 с.</summary>
    void BlinkRightSignal()
    {
        SafeToggle(Turnsignal_R);
    }

    /// <summary>Инвертирует видимость левого поворотника. Вызывается InvokeRepeating каждые 0.5 с.</summary>
    void BlinkLeftSignal()
    {
        SafeToggle(Turnsignal_L);
    }

    /// <summary>Безопасно задаёт активность GameObject, проверяя его на null.</summary>
    /// <param name="obj">Целевой GameObject.</param>
    /// <param name="state">Желаемое состояние активности.</param>
    void SafeSetActive(GameObject obj, bool state)
    {
        if (obj != null)
            obj.SetActive(state);
    }

    /// <summary>Безопасно инвертирует активность GameObject, проверяя его на null.</summary>
    /// <param name="obj">Целевой GameObject.</param>
    void SafeToggle(GameObject obj)
    {
        if (obj != null)
            obj.SetActive(!obj.activeSelf);
    }
}