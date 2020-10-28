//
//  DefaultTextFieldStyle.swift
//  mySiteEditor
//
//  Created by Krzysztof Maraszkiewicz on 28/10/2020.
//

import SwiftUI

struct DefaultTextFieldStyle: TextFieldStyle {
    func _body(configuration: TextField<Self._Label>) -> some View {
        configuration
            .frame(height: 50, alignment: .center)
            .padding(EdgeInsets(top: 0, leading: 10, bottom: 0, trailing: 10))
            .overlay(
                    RoundedRectangle(cornerRadius: 2)
                        .stroke(Color.blue, lineWidth: 1)
                )
    }
}
