using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Compx102H
{
  /// <summary>
  /// <para>Wind farm designer form for COMPX102-21H Assignment 1.</para>
  /// <para>This starting point implementation allows the user to click
  /// in a picture box to produce grey wind turbines. Your task is to
  /// extend it to produce different kinds of wind turbines and to edit 
  /// them in different ways.</para>
  /// <para>Please see the assignment handout for details. Also please
  /// look at the WindTurbine class, which contains several methods and
  /// properties that will help you to solve this assignment.</para>
  /// <para>Written by Robi Malik, 2020-2021.</para>
  /// </summary>
  public partial class WindFarmForm : Form
  {
    //####################################################################
    //# Instance Variables
    /// <summary>
    /// List of all the turbines currently in the wind farm.
    /// </summary>
    private List<WindTurbine> _turbines;
    private WindTurbine _selectedTurbine; // Track the currently selected turbine
    private bool _isDragging = false;
    private WindTurbine _draggedTurbine = null;
    private Point _dragStartPoint;
    private WindTurbine _hoveredTurbine = null;


    //####################################################################
    //# Constructor
    public WindFarmForm()
    {
      _turbines = new List<WindTurbine>();
      InitializeComponent();
      _heightTrackBar.Minimum = 1; // Set minimum height value
      _heightTrackBar.Maximum = 200; // Set maximum height value
      _radiusTrackBar.Minimum = 0; 
      _radiusTrackBar.Maximum = 100; 
      _radiusTrackBar.Value = 50; // Default to 0.5 (50%)
      _numberOfBladesUpDown.Value = 4; // Set a default value
      _capacityUpDown.Value = 1.0m; // Set a default value
      _clockwiseCheckBox.Checked = true; 
      _poleColorButton.BackColor = Color.Gray; // Set a default color
      _rotorColorButton.BackColor = Color.White; // Set a default color
      UpdateStatusLabel(); // Initialize the status label
    }


    //####################################################################
    //# Auxiliary Methods
    /// <summary>
    /// Displays all the wind turbines in the given graphics context.
    /// including if a windturbine needs to be highlighted
    /// </summary>
    private void Draw(Graphics paper)
    {
      foreach (WindTurbine turbine in _turbines) {
        bool isHovered = turbine == _hoveredTurbine;
        turbine.Draw(paper, turbine == _selectedTurbine, isHovered);
      }
    }


    //####################################################################
    //# Event Handlers
    /// <summary>
    /// Event handler called when the form needs redrawing.
    /// Causes all the wind turbines to be re-displayed.
    /// You do not need to change this method.
    /// </summary>
    private void PictureBoxWindFarmPaint(object sender, PaintEventArgs e)
    {
      Graphics paper = e.Graphics;
      Draw(paper);
    }

    /// <summary>
    /// Mouse-click handler of the picture box.
    /// You need to change this method.
    /// </summary>
    private void PictureBoxWindFarmMouseClick(object sender, MouseEventArgs e)
    {
      // Read mouse-click position
      int x = e.X;
      int y = e.Y;

      // Check if an existing turbine was clicked
      foreach (WindTurbine existingTurbine in _turbines) // Rename turbine to existingTurbine
      {
        if (existingTurbine.IsPoleClicked(x, y)) {
          // Set the selected turbine
          _selectedTurbine = existingTurbine;
          UpdateControlsForSelectedTurbine(existingTurbine);
          _pictureBoxWindFarm.Refresh();
          return; // Exit if a turbine was clicked
        }
      }

      // If no existing turbine was clicked, create a new one
      WindTurbine newTurbine = new WindTurbine(100, 0.5f, 4, _clockwiseCheckBox.Checked, _poleColorButton.BackColor, 
        _rotorColorButton.BackColor, (decimal) _capacityUpDown.Value, x, y );

      _turbines.Add(newTurbine); // Add the new turbine to the list
      _selectedTurbine = newTurbine; // Set the newly created turbine as selected
      _pictureBoxWindFarm.Refresh(); // Refresh the picture box to show changes

      UpdateStatusLabel(); // Update the status label
    }
    /// <summary>
    /// Event handler that updates the user interface controls with the properties
    /// of the specified selected wind turbine. 
    /// </summary>
    /// <param name="turbine"></param>
    private void UpdateControlsForSelectedTurbine(WindTurbine turbine)
    {
      _heightTrackBar.Value = turbine.PoleHeight;
      _numberOfBladesUpDown.Value = turbine.NumberOfBlades;
      _capacityUpDown.Value = turbine.Capacity;
      _clockwiseCheckBox.Checked = turbine.Clockwise;
      _poleColorButton.BackColor = turbine.PoleColor;
      _rotorColorButton.BackColor = turbine.RotorColor;
    }
    /// <summary>
    /// Tick event handler of animation timer.
    /// This method is called 50 times per second. 
    /// It rotates the rotors of all wind turbines slightly and redraws the picture box,
    /// producing the impression of rotating wind turbines.
    /// You do not need to change this method.
    /// </summary>
    private void AnimationTimerTick(object sender, EventArgs e)
    {
      // Rotate each rotor by 5 degrees
      foreach (WindTurbine turbine in _turbines) {
        turbine.Rotate(5.0f);
      }
      // Force redraw of the picture box to show changes
      _pictureBoxWindFarm.Refresh();
    }
    /// <summary>
    /// Scroll bar handler for changing the height of the windturbine
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _heightTrackBar_Scroll(object sender, EventArgs e)
    {
      if (_selectedTurbine != null) {
        // Adjust the height of the selected turbine based on the track bar value
        _selectedTurbine.PoleHeight = _heightTrackBar.Value;
        // Refresh the picture box to show the updated turbine
        _pictureBoxWindFarm.Refresh();
      }
    }

    /// <summary>
    /// Event handler to adding more blades on windturbine.
    /// Reads the value of the slider and converts into the amount
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _numberOfBladesUpDown_ValueChanged(object sender, EventArgs e)
    {
      if (_selectedTurbine != null) {
        // Update the number of blades in the selected turbine
        _selectedTurbine.NumberOfBlades = (int) _numberOfBladesUpDown.Value;
        // Refresh the picture box to show the updated turbine
        _pictureBoxWindFarm.Refresh();
      }
    }
    /// <summary>
    /// event handler for when the capacity changes and updates the status label
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _capacityUpDown_ValueChanged(object sender, EventArgs e)
    {
      if (_selectedTurbine != null) {
        // Update selected turbine's capacity
        _selectedTurbine.Capacity = _capacityUpDown.Value;
        // Update the status label
        UpdateStatusLabel(); 
      }
    }
    /// <summary>
    /// CheckBox event handler for making the windmill turn clockwise.
    /// if unchecked it will turn counter clockwise.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _clockwiseCheckBox_CheckedChanged(object sender, EventArgs e)
    {
      // Update the direction of the selected turbine based on the checkbox
      if (_selectedTurbine != null) {
        _selectedTurbine.Clockwise = _clockwiseCheckBox.Checked;
      }
    }
    /// <summary>
    /// Click event handler for opening the colour picker
    /// To change the windturbine's Pole colour
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _poleColorButton_Click(object sender, EventArgs e)
    {
      // Create and show the color dialog
      using (ColorDialog colorDialog = new ColorDialog()) {
        // Set the initial color to the current button color
        colorDialog.Color = _poleColorButton.BackColor;

        // Show the dialog and check if the user clicked OK
        if (colorDialog.ShowDialog() == DialogResult.OK) {
          // Update the button's background color
          _poleColorButton.BackColor = colorDialog.Color;

          // Update the selected turbine's pole color
          if (_selectedTurbine != null) {
            _selectedTurbine.PoleColor = colorDialog.Color;
          }

          // Refresh the picture box to show the updated turbine
          _pictureBoxWindFarm.Refresh();
        }
      }
    }
    /// <summary>
    /// Click event handler for opening the colour picker
    /// To change the windturbine's rotor colour
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _rotorColorButton_Click(object sender, EventArgs e)
    {
      // Create and show the color dialog
      using (ColorDialog colorDialog = new ColorDialog()) {
        // Set the initial color to the current button color
        colorDialog.Color = _rotorColorButton.BackColor;

        // Show the dialog and check if the user clicked OK
        if (colorDialog.ShowDialog() == DialogResult.OK) {
          // Update the button's background color
          _rotorColorButton.BackColor = colorDialog.Color;

          // Update the selected turbine's rotor color
          if (_selectedTurbine != null) {
            _selectedTurbine.RotorColor = colorDialog.Color;
          }

          // Refresh the picture box to show the updated turbine
          _pictureBoxWindFarm.Refresh();
        }
      }
    }
    /// <summary>
    /// Click Event Handler for the Clear button
    /// Clears every Windturbine in the picture box
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _clearButton_Click(object sender, EventArgs e)
    {
      // Clear all turbines from the wind farm
      _turbines.Clear();

      // Refresh the picture box to show the updated state
      _pictureBoxWindFarm.Refresh();

      UpdateStatusLabel(); // Update the status label
    }
    /// <summary>
    /// Scroll bar handler for changing the size of the rotor
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _radiusTrackBar_Scroll(object sender, EventArgs e)
    {
      if (_selectedTurbine != null) {
        float newRadius = _radiusTrackBar.Value / 100f; // Convert to 0–1 range
        _selectedTurbine.RotorRadius = newRadius;

        _pictureBoxWindFarm.Refresh(); // Refresh to show updated turbine
      }
    }
    /// <summary>
    /// Mouse move event handler for when the Windturbine is being dragged 
    /// And when its not being dragged.
    /// Highlights the pole of the turbine when the mouse is hovering over the Windturbine
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _pictureBoxWindFarm_MouseMove(object sender, MouseEventArgs e)
    {
      if (_isDragging && _draggedTurbine != null) {
        // Calculate the change in mouse position since the last move event
        float dragX = e.X - _dragStartPoint.X; 
        float dragY = e.Y - _dragStartPoint.Y; 

        // Update the position of the currently dragged turbine by adding the movement deltas
        _draggedTurbine.CentreX += dragX;
        _draggedTurbine.CentreY += dragY;

        // Update the starting point for the next mouse move
        _dragStartPoint = new Point(e.X, e.Y);

        // Refresh the PictureBox to redraw the turbines at their new positions
        _pictureBoxWindFarm.Refresh();
      } else {
        // If not dragging, check if the mouse is over any turbine
        WindTurbine hoveredTurbine = null; 
        foreach (WindTurbine turbine in _turbines) {
          // Check if the mouse is over the pole of the current turbine
          if (turbine.IsPoleClicked(e.X, e.Y)) {
            hoveredTurbine = turbine; // Set the hovered turbine
            break; // Exit the loop if a turbine is found
          }
        }

        // Update the hovered turbine if it has changed
        if (_hoveredTurbine != hoveredTurbine) {
          _hoveredTurbine = hoveredTurbine; // Update the currently hovered turbine
          _pictureBoxWindFarm.Refresh();// Refresh the PictureBox to redraw with the new hover state
        }
      }
    }
    /// <summary>
    /// MouseDown Handler for when user holds down the left click on a Windturbine
    /// to make dragging work
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _pictureBoxWindFarm_MouseDown(object sender, MouseEventArgs e)
    {
      //Checks if the Left click was pressed
      if (e.Button == MouseButtons.Left) {
        //Checks through the windturbine list
        foreach (WindTurbine turbine in _turbines) {
          //check if the left click, clicked the pole
          if (turbine.IsPoleClicked(e.X, e.Y)) {
            //Set dragging statment to true
            _isDragging = true;
            //store turbine thats being dragged
            _draggedTurbine = turbine;
            //record the starting point of the drag
            _dragStartPoint = new Point(e.X, e.Y);
            //exit method
            return; 
          }
        }
      }
    }
    /// <summary>
    /// MouseUp Handler for when the mouse is not on top of a windturbine
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _pictureBoxWindFarm_MouseUp(object sender, MouseEventArgs e)
    {
      //check if the left mouse was released
      if (e.Button == MouseButtons.Left) {
        //_isDragging turns into false to indicate that the dragging has stopped
        _isDragging = false;
        //clear the reference to the dragged turbine
        _draggedTurbine = null;
      }
    }
    /// <summary>
    /// Double click event handler for when the user double clicks on a windturbine
    /// when the user double cicks on the pole, it will duplicate at an offset location
    /// And updates the status label at the same time
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _pictureBoxWindFarm_MouseDoubleClick(object sender, MouseEventArgs e)
    {
      // Get the mouse position
      int x = e.X;
      int y = e.Y;

      // Check if any turbine is clicked
      foreach (WindTurbine turbine in _turbines) {
        if (turbine.IsPoleClicked(x, y)) {
          // Duplicate the turbine at a slight offset
          WindTurbine newTurbine = new WindTurbine(turbine.PoleHeight, turbine.RotorRadius, turbine.NumberOfBlades, turbine.Clockwise, 
            turbine.PoleColor, turbine.RotorColor, turbine.Capacity, (int) (turbine.CentreX + 10), (int) (turbine.CentreY + 10)  );
          _turbines.Add(newTurbine); // Add the new turbine to the list
          _pictureBoxWindFarm.Refresh(); // Refresh the picture box to show the new turbine
          UpdateStatusLabel(); // Update the status label
          return; // Exit the method after duplicating
        }
      }
    }
    /// <summary>
    /// Event handler for updating the status label
    /// Reads and calculates the amount of capacity each wind turbine is producing
    /// Then updates the label at the bottom left
    /// </summary>
    private void UpdateStatusLabel()
    {
      int turbineCount = _turbines.Count; // Get number of turbines
      decimal totalCapacity = 0; // Initialize total capacity

      // Calculate total capacity
      foreach (WindTurbine turbine in _turbines) {
        totalCapacity += turbine.Capacity; // Add each turbine's capacity
      }

      // Update status label text with formatted string
      _statusLabel.Text = $"These {turbineCount} wind turbines can generate a total of {totalCapacity:F1} MW of power.";
    }
  }
}
