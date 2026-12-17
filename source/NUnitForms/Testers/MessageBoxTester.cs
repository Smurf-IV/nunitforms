#region Copyright (c) 2003-2005, Luke T. Maxon : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2005, Luke T. Maxon
' Modernisation 2026-2026 Smurf.IV
' All rights reserved.
' 
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
' 
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
' 	following disclaimer.
' 
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
' 	the following disclaimer in the documentation and/or other materials provided with the distribution.
' 
' * Neither the name of the author nor the names of its contributors may be used to endorse or 
' 	promote products derived from this software without specific prior written permission.
' 
' THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED
' WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A
' PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR
' ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
' LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
' INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
' OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN
' IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
'
' ******************************************************************************************************************/

#endregion

using System;
using System.Windows.Forms;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.Testers;

/// <summary>
/// A ControlTester for MessageBoxes.  
/// Allows you to handle and test MessageBoxes by pressing any of the
/// buttons that ordinarily appear on them.
/// </summary>
/// <remarks>
/// It does not extend ControlTester because MessageBoxes are not controls.</remarks>
/// <code>
/// public void MessageBoxHandler
/// {
/// 	MessageBoxTester messageBox = new MessageBoxTester( "MessageBoxName" );
/// 	Assert.AreEqual( "MessageBoxText", messageBox.Text );
///   Assert.AreEqual( "MessageBoxTitle", messageBox.Title );
/// 	messageBox.SendCommand( MessageBoxTester.Command.OK );
/// }
/// </code>
public class MessageBoxTester : Tester<MessageBox, MessageBoxTester>
{
    #region Command enum

    /// <summary>
    /// Available commands you can send to the MessageBox.
    /// </summary>
    /// <remarks>
    /// There are convenience methods for the standard buttons, so you should not need
    /// to use these directly.
    /// </remarks>
    // ReSharper disable InconsistentNaming
    public enum Command
    {
        /// <summary>
        /// Represents an unknown message box command.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Represents an OK button on a <see cref="MessageBox"/>.
        /// </summary>
        OK = 1,
        /// <summary>
        /// Represents a Cancel button on a <see cref="MessageBox"/>.
        /// </summary>
        Cancel = 2,
        /// <summary>
        /// Represents an Abort button on a <see cref="MessageBox"/>.
        /// </summary>
        Abort = 3,
        /// <summary>
        /// Represents a Retry button on a <see cref="MessageBox"/>.
        /// </summary>
        Retry = 4,
        /// <summary>
        /// Represents an Ignore button on a <see cref="MessageBox"/>.
        /// </summary>
        Ignore = 5,
        /// <summary>
        /// Represents a Yes button on a <see cref="MessageBox"/>.
        /// </summary>
        Yes = 6,
        /// <summary>
        /// Represents a No button on a <see cref="MessageBox"/>.
        /// </summary>
        No = 7,
        /// <summary>
        /// Represents a Close button on a <see cref="MessageBox"/>.
        /// </summary>
        Close = 8,
        /// <summary>
        /// Represents a Close button on a <see cref="MessageBox"/>.
        /// </summary>
        Help = 9
    }
    // ReSharper restore InconsistentNaming

    #endregion

    private const int IconControlId = 0x14;
    private const int IconErrorResourceId = 32513;
    private const int IconQuestionResourceId = 32514;
    private const int IconWarningResourceId = 32515;
    private const int IconInformationResourceId = 32516;
    private const uint StmGetIcon = 0x0171;
    private const int ButtonTypeMask = 0x000F;
    private const int ButtonDefaultPushStyle = 0x0001;
    private const MessageBoxButtons CancelTryContinueButtons = (MessageBoxButtons)6;

    private readonly IntPtr _handle = new(0);

    /// <summary>
    /// Initializes a new instance of the <see cref="MessageBoxTester"/> class.
    /// </summary>
    public MessageBoxTester()
    {
    }

    /// <summary>
    /// Creates a MessageBoxTester with the specified handle.  NUnitForms
    /// users probably won't use this directly.  Use the other constructor.
    /// </summary>
    /// <param name="handle">The handle of the MessageBox to test.</param>
    public MessageBoxTester(IntPtr handle)
        : base(null)
    {
        this._handle = handle;
    }

    /// <summary>
    /// Deprecated in favor of the constructor taking the box's handle as argument.
    /// </summary>
    /// <param name="name">The name of the MessageBox to test.</param>
    [Obsolete("Deprecated in favor of the constructor taking the box's handle as argument.")]
    public MessageBoxTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Returns the caption on the message box we are testing.
    /// </summary>
    public string Title => WindowHandle.GetCaption(FindMessageBox());

    /// <summary>
    /// Returns the text of the message box we are testing.
    /// </summary>
    public string Text => WindowHandle.GetText(FindMessageBox());

    /// <summary>
    /// Returns the icon displayed by the message box.
    /// </summary>
    public MessageBoxIcon Icon => GetMessageBoxIcon(FindMessageBox());

    /// <summary>
    /// Returns the buttons displayed by the message box.
    /// </summary>
    public MessageBoxButtons Buttons => GetMessageBoxButtons(FindMessageBox());

    /// <summary>
    /// Returns the default button displayed by the message box.
    /// </summary>
    public MessageBoxDefaultButton DefaultButton => GetMessageBoxDefaultButton(FindMessageBox());

    /// <summary>
    /// Gets the result of the button clicked through this tester.
    /// </summary>
    public DialogResult DialogResult { get; private set; }

    /// <summary>
    /// Sends a command to the MessageBox.
    /// </summary>
    /// <param name="cmd">The <see cref="Command"/> to send to this <see cref="MessageBox"/>.</param>
    public void SendCommand(Command cmd)
    {
        IntPtr box = FindMessageBox();
        if (cmd == Command.Close)
        {
            Win32.DestroyWindow(box);
            return;
        }

        System.Windows.Forms.DialogResult result = GetDialogResult(cmd);
        if (result != System.Windows.Forms.DialogResult.None
            && Win32.GetDlgItem(box, (int)cmd) != IntPtr.Zero)
        {
            DialogResult = result;
        }
        Win32.SendMessage(box, (int)Win32.WindowMessages.WM_COMMAND, (UIntPtr)((uint)cmd), IntPtr.Zero);
    }

    /// <summary>
    /// Clicks the Ok button of a MessageBox.
    /// </summary>
    public void ClickOk()
    {
        SendCommand(Command.OK);
    }

    /// <summary>
    /// Clicks the Abort button of a MessageBox.
    /// </summary>
    public void ClickAbort()
    {
        SendCommand(Command.Abort);
    }

    /// <summary>
    /// Clicks the Retry button of a MessageBox.
    /// </summary>
    public void ClickRetry()
    {
        SendCommand(Command.Retry);
    }

    /// <summary>
    /// Clicks the Yes button of a MessageBox.
    /// </summary>
    public void ClickYes()
    {
        SendCommand(Command.Yes);
    }

    /// <summary>
    /// Clicks the No button of a MessageBox.
    /// </summary>
    public void ClickNo()
    {
        SendCommand(Command.No);
    }

    /// <summary>
    /// Clicks the cancel button of a MessageBox.
    /// </summary>
    public void ClickCancel()
    {
        SendCommand(Command.Cancel);
    }

    private static MessageBoxIcon GetMessageBoxIcon(IntPtr box)
    {
        IntPtr iconControl = Win32.GetDlgItem(box, IconControlId);
        if (iconControl == IntPtr.Zero)
        {
            return MessageBoxIcon.None;
        }

        IntPtr icon = Win32.SendMessage(iconControl, StmGetIcon, UIntPtr.Zero, IntPtr.Zero);
        if (icon == IntPtr.Zero)
        {
            return MessageBoxIcon.None;
        }

        if (icon == LoadSystemIcon(IconErrorResourceId))
        {
            return MessageBoxIcon.Error;
        }
        if (icon == LoadSystemIcon(IconQuestionResourceId))
        {
            return MessageBoxIcon.Question;
        }
        if (icon == LoadSystemIcon(IconWarningResourceId))
        {
            return MessageBoxIcon.Warning;
        }
        if (icon == LoadSystemIcon(IconInformationResourceId))
        {
            return MessageBoxIcon.Information;
        }

        return MessageBoxIcon.None;
    }

    private static IntPtr LoadSystemIcon(int resourceId)
    {
        return Win32.LoadIcon(IntPtr.Zero, (IntPtr)resourceId);
    }

    private static MessageBoxButtons GetMessageBoxButtons(IntPtr box)
    {
        if (Win32.GetDlgItem(box, 10) != IntPtr.Zero || Win32.GetDlgItem(box, 11) != IntPtr.Zero)
        {
            return CancelTryContinueButtons;
        }
        if (HasButton(box, Command.Abort))
        {
            return MessageBoxButtons.AbortRetryIgnore;
        }
        if (HasButton(box, Command.Yes))
        {
            return HasButton(box, Command.Cancel) ? MessageBoxButtons.YesNoCancel : MessageBoxButtons.YesNo;
        }
        if (HasButton(box, Command.Retry))
        {
            return MessageBoxButtons.RetryCancel;
        }
        return HasButton(box, Command.Cancel) ? MessageBoxButtons.OKCancel : MessageBoxButtons.OK;
    }

    private static MessageBoxDefaultButton GetMessageBoxDefaultButton(IntPtr box)
    {
#if NET6_0_OR_GREATER
        if (IsDefaultButton(Win32.GetDlgItem(box, (int)Command.Help)))
        {
            return MessageBoxDefaultButton.Button4;
        }
#endif

        int[] buttonIds = GetMessageBoxButtons(box) switch
        {
            MessageBoxButtons.OK => [(int)Command.OK],
            MessageBoxButtons.OKCancel => [(int)Command.OK, (int)Command.Cancel],
            MessageBoxButtons.AbortRetryIgnore => [(int)Command.Abort, (int)Command.Retry, (int)Command.Ignore],
            MessageBoxButtons.YesNoCancel => [(int)Command.Yes, (int)Command.No, (int)Command.Cancel],
            MessageBoxButtons.YesNo => [(int)Command.Yes, (int)Command.No],
            MessageBoxButtons.RetryCancel => [(int)Command.Retry, (int)Command.Cancel],
            CancelTryContinueButtons => [(int)Command.Cancel, 10, 11],
            _ => []
        };

        for (int i = 0; i < buttonIds.Length; i++)
        {
            IntPtr button = Win32.GetDlgItem(box, buttonIds[i]);
            if (IsDefaultButton(button))
            {
                return i switch
                {
                    1 => MessageBoxDefaultButton.Button2,
                    2 => MessageBoxDefaultButton.Button3,
                    _ => MessageBoxDefaultButton.Button1
                };
            }
        }

        return MessageBoxDefaultButton.Button1;
    }

    private static bool IsDefaultButton(IntPtr button)
    {
        if (button == IntPtr.Zero)
        {
            return false;
        }

        int style = Win32.GetWindowLong(button, Win32.GWL_STYLE);
        return (style & ButtonTypeMask) == ButtonDefaultPushStyle;
    }

    private static bool HasButton(IntPtr box, Command command)
    {
        return Win32.GetDlgItem(box, (int)command) != IntPtr.Zero;
    }

    private static System.Windows.Forms.DialogResult GetDialogResult(Command command)
    {
        return command switch
        {
            Command.OK => System.Windows.Forms.DialogResult.OK,
            Command.Cancel => System.Windows.Forms.DialogResult.Cancel,
            Command.Abort => System.Windows.Forms.DialogResult.Abort,
            Command.Retry => System.Windows.Forms.DialogResult.Retry,
            Command.Ignore => System.Windows.Forms.DialogResult.Ignore,
            Command.Yes => System.Windows.Forms.DialogResult.Yes,
            Command.No => System.Windows.Forms.DialogResult.No,
            _ => System.Windows.Forms.DialogResult.None
        };
    }

    private IntPtr FindMessageBox()
    {
        IntPtr foundWindowHandle = IntPtr.Zero;

        if (_handle != new IntPtr(0))
        {
            return _handle;
        }

        IntPtr desktop = Win32.GetDesktopWindow();
        Win32.EnumChildWindows(
            desktop,
            delegate (IntPtr hwnd, IntPtr _)
            {
                if (WindowHandle.IsDialog(hwnd))
                {
                    if (Name == null || WindowHandle.GetCaption(hwnd) == Name)
                    {
                        foundWindowHandle = hwnd;
                    }
                }
                return 1;
            },
            IntPtr.Zero);

        if (foundWindowHandle == IntPtr.Zero)
        {
            ThrowHelper.ThrowControlNotVisibleException("Message Box not visible");
        }
        return foundWindowHandle;
    }
}